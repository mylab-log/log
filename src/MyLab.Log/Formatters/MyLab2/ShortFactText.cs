using MyLab.Log.Core;
using MyLab.Log.Serializing.SeparatedString;

namespace MyLab.Log.Formatters.MyLab2;

static class ShortFactText
{
    const int MaxLength = 200;

    public static bool TryFormat(LogFactCollection facts, out string? text)
    {
        var factValues = facts
            .Select(fact => fact.Value)
            .ToArray();

        text = null;

        if (factValues.Length == 0 ||
            factValues.Any(value => !SeparatedStringFactsSrializer.IsSupportedType(value?.GetType())))
            return false;

        text = SeparatedStringFactsSrializer.Serialize(facts);

        if (text.Length > MaxLength)
        {
            text = null;
            return false;
        }

        return true;
    }
}
