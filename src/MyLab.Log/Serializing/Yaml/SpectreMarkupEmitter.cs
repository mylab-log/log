using System.Reflection;
using System.Text;
using MyLab.Log.Core;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace MyLab.Log.Serializing.Yaml;

class SpectreMarkupEmitter : IEmitter
{
    readonly Colorizing _colorizing;
    readonly SteppingEmitter _innerEmitter = new();
    readonly StringBuilder _markupOutput = new();

    readonly Stack<bool> _mappingExpectKeyStack = new();

    public SpectreMarkupEmitter(Colorizing colorizing)
    {
        _colorizing = colorizing;
    }

    public string GetMarkup() => _markupOutput.ToString();

    public void Emit(ParsingEvent @event)
    {
        // Emitter.Emit держит события в очереди и сбрасывает сразу несколько,
        // когда их хватает для lookahead. Публичный вызов на втором ключе
        // писал бы "Id: 10\r\nValue:" одним куском и красил всё как ключ.
        _innerEmitter.Emit(@event, ColorWrittenEvent);
    }

    void ColorWrittenEvent(ParsingEvent processed, string chunk)
    {
        var isKey = _mappingExpectKeyStack.Count > 0 && IsValueEvent(processed) && _mappingExpectKeyStack.Peek();

        if (chunk.Length > 0)
        {
            var color = GetColor(processed, isKey);
            if (color != null)
                _markupOutput.Append(_colorizing.Colorize(chunk, color));
            else
                _markupOutput.Append(_colorizing.Escape(chunk));
        }

        UpdateState(processed);
    }

    void UpdateState(ParsingEvent @event)
    {
        switch (@event)
        {
            case MappingStart:
                _mappingExpectKeyStack.Push(true);
                break;

            case MappingEnd:
                _mappingExpectKeyStack.Pop();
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

    void ToggleParentMappingState()
    {
        if (_mappingExpectKeyStack.Count > 0)
        {
            bool current = _mappingExpectKeyStack.Pop();
            _mappingExpectKeyStack.Push(!current);
        }
    }

    static bool IsValueEvent(ParsingEvent @event) =>
        @event is Scalar or MappingStart or SequenceStart or AnchorAlias;

    static string? GetColor(ParsingEvent @event, bool isKey)
    {
        switch (@event)
        {
            case Comment:
                return Colorizing.YamlCommentColor;

            case DocumentStart or DocumentEnd:
                return Colorizing.YamlDocumentStartEndColor;

            case AnchorAlias:
                return Colorizing.YamlAnchorColor;

            case Scalar scalar:
                if (isKey)
                    return Colorizing.YamlScalarKeyColor;

                if (scalar.Style is ScalarStyle.SingleQuoted or ScalarStyle.DoubleQuoted
                    or ScalarStyle.Literal or ScalarStyle.Folded)
                    return Colorizing.YamlScalarStringColor;

                string val = scalar.Value;
                if (val is "true" or "false" or "null" or "~" or "")
                    return Colorizing.YamlScalarPlainColor;

                if (double.TryParse(val, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out _))
                    return Colorizing.YamlDoubleColor;

                return Colorizing.YamlScalarDefaultColor;

            default:
                return null;
        }
    }

    /// <summary>
    /// Гоняет события через <see cref="Emitter"/> по одному обработанному событию.
    /// Публичный <see cref="Emitter.Emit"/> за один вызов может записать текст нескольких событий.
    /// </summary>
    sealed class SteppingEmitter
    {
        const BindingFlags InstancePrivate = BindingFlags.Instance | BindingFlags.NonPublic;

        readonly StringWriter _writer = new();
        readonly Emitter _emitter;
        readonly Queue<ParsingEvent> _events;
        readonly Func<bool> _needMoreEvents;
        readonly Action<ParsingEvent> _analyzeEvent;
        readonly Action<ParsingEvent> _stateMachine;

        public SteppingEmitter()
        {
            _emitter = new Emitter(_writer);
            var type = typeof(Emitter);

            _events = type.GetField("events", InstancePrivate)?.GetValue(_emitter) as Queue<ParsingEvent>
                ?? throw new InvalidOperationException("YamlDotNet Emitter no longer exposes its event queue.");

            _needMoreEvents = Bind<Func<bool>>(type, "NeedMoreEvents");
            _analyzeEvent = Bind<Action<ParsingEvent>>(type, "AnalyzeEvent");
            _stateMachine = Bind<Action<ParsingEvent>>(type, "StateMachine");
        }

        public void Emit(ParsingEvent @event, Action<ParsingEvent, string> onWritten)
        {
            _events.Enqueue(@event);

            while (!_needMoreEvents())
            {
                var current = _events.Peek();
                var start = _writer.GetStringBuilder().Length;

                _analyzeEvent(current);
                _stateMachine(current);
                _events.Dequeue();

                var written = _writer.GetStringBuilder().Length - start;
                var chunk = written > 0
                    ? _writer.GetStringBuilder().ToString(start, written)
                    : string.Empty;
                onWritten(current, chunk);
            }
        }

        TDelegate Bind<TDelegate>(Type type, string methodName) where TDelegate : Delegate
        {
            var method = type.GetMethod(methodName, InstancePrivate)
                ?? throw new InvalidOperationException($"YamlDotNet Emitter no longer has {methodName}.");

            return (TDelegate)Delegate.CreateDelegate(typeof(TDelegate), _emitter, method);
        }
    }
}
