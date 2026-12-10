using Spectre.Console;

namespace MyLab.Log.Core;

class Colorizing(bool enabled)
{
    public bool Enabled => enabled;

    public const string YamlCommentColor = "grey";
    public const string YamlDocumentStartEndColor = "bold magenta";
    public const string YamlAnchorColor = "yellow";
    /// <summary>
    /// For mapping key
    /// </summary>
    public const string YamlScalarKeyColor = "bold cyan";
    /// <summary>
    /// For string value
    /// </summary>
    public const string YamlScalarStringColor = "green";
    /// <summary>
    /// For "true" or "false" or "null" or "~" or ""
    /// </summary>
    public const string YamlScalarPlainColor = "magenta";
    public const string YamlDoubleColor = "yellow";
    public const string YamlScalarDefaultColor = "green";

    public const string TraceLevelMarkupColor = "grey on black";
    public const string DebugLevelMarkupColor = "grey on black";
    public const string InformationLevelMarkupColor = "green on black";
    public const string WarningLevelMarkupColor = "bold yellow on black";
    public const string ErrorLevelMarkupColor = "black on red";
    public const string CriticalLevelMarkupColor = "bold white on red";

    public const string MessageColor = "white";
    public const string HeaderColor = "grey";

    public static readonly Colorizing Disabled = new(false); 

    public string Colorize(string text, string color) => enabled ? $"[{color}]{Markup.Escape(text)}[/]" : text;

    public string Escape(string text) => enabled ? Markup.Escape(text) : text;
}