using MyLab.Log.Core;
using MyLab.Log.Serializing.SeparatedString;

namespace MyLab.Log.Formatters.MyLab2;

class ShortFactTextFormatter(Colorizing colorizing)
{
    const int MaxLength = 200;

    readonly SeparatedStringFactsSerializer _serializer = new (colorizing);

    public bool TryFormat(LogFactCollection facts, out string? text)
    {
        var factValues = facts
            .Select(fact => fact.Value)
            .ToArray();

        text = null;

        if (factValues.Length == 0 ||
            factValues.Any(value => !SeparatedStringFactsSerializer.IsSupportedType(value?.GetType())))
            return false;

        text = _serializer.Serialize(facts);

        if (text.Length > MaxLength)
        {
            text = null;
            return false;
        }

        return true;
    }
}
