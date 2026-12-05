using Microsoft.Extensions.Logging;

namespace MyLab.Log.Core;

public record LogFact(string Name, object? Value, LogLevel Level = LogLevel.None);