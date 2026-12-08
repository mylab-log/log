using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace MyLab.Log.Serializing.Yaml;

class SpectreMarkupEmitter : IEmitter
{
    private readonly IEmitter _innerEmitter;
    private readonly StringWriter _bufferWriter;
    private readonly StringBuilder _markupOutput = new();

    // Стек состояний для отслеживания: находимся ли мы внутри Mapping (словарь/объект)
    // и является ли текущий элемент ключом или значением.
    private readonly Stack<bool> _mappingExpectKeyStack = new();

    public SpectreMarkupEmitter()
    {
        _bufferWriter = new StringWriter();
        _innerEmitter = new Emitter(_bufferWriter);
    }

    public string GetMarkup() => _markupOutput.ToString();

    public void Emit(ParsingEvent @event)
    {
        // 1. Определяем, является ли текущее событие ключом в Mapping
        bool isKey = false;
        if (_mappingExpectKeyStack.Count > 0 && IsValueEvent(@event))
        {
            isKey = _mappingExpectKeyStack.Peek();
        }

        // 2. Передаем событие реальному Emitter'у YamlDotNet
        _innerEmitter.Emit(@event);
        _bufferWriter.Flush();

        // 3. Забираем только что сгенерированный кусок YAML-текста
        string chunk = _bufferWriter.ToString();
        _bufferWriter.GetStringBuilder().Clear();

        if (!string.IsNullOrEmpty(chunk))
        {
            // Экранируем спецсимволы Spectre.Console (например, квадратные скобки массивов)
            string escaped = Markup.Escape(chunk);
            string color = GetColor(@event, isKey);

            if (color != null)
                _markupOutput.Append($"[{color}]{escaped}[/]");
            else
                _markupOutput.Append(escaped);
        }

        // 4. Обновляем состояние вложенности (Mappings / Sequences)
        UpdateState(@event);
    }

    private void UpdateState(ParsingEvent @event)
    {
        switch (@event)
        {
            case MappingStart:
                // Начался объект/словарь: первым элементом в нем всегда идет ключ
                _mappingExpectKeyStack.Push(true);
                break;

            case MappingEnd:
                _mappingExpectKeyStack.Pop();
                // Если этот Mapping сам был ключом или значением во внешнем Mapping, переключаем ожидание
                ToggleParentMappingState();
                break;

            case SequenceEnd:
                ToggleParentMappingState();
                break;

            case Scalar:
            case AnchorAlias:
                ToggleParentMappingState();
                break;
        }
    }

    private void ToggleParentMappingState()
    {
        if (_mappingExpectKeyStack.Count > 0)
        {
            bool current = _mappingExpectKeyStack.Pop();
            _mappingExpectKeyStack.Push(!current); // ключ -> значение -> ключ
        }
    }

    private static bool IsValueEvent(ParsingEvent @event) =>
        @event is Scalar or MappingStart or SequenceStart or AnchorAlias;

    private static string? GetColor(ParsingEvent @event, bool isKey)
    {
        switch (@event)
        {
            case Comment:
                return "grey";

            case DocumentStart or DocumentEnd:
                return "bold magenta";

            case AnchorAlias:
                return "yellow";

            case Scalar scalar:
                if (isKey)
                    return "bold cyan";

                // Если строка взята в кавычки или это многострочный блок (| / >) — это точно строка
                if (scalar.Style is ScalarStyle.SingleQuoted or ScalarStyle.DoubleQuoted
                    or ScalarStyle.Literal or ScalarStyle.Folded)
                    return "green";

                // Для Plain-скаляров проверяем тип значения
                string val = scalar.Value;
                if (val is "true" or "false" or "null" or "~" or "")
                    return "magenta";

                if (double.TryParse(val, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out _))
                    return "yellow";

                return "green";

            default:
                return null;
        }
    }
}