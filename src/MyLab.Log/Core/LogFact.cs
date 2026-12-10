using Microsoft.Extensions.Logging;

namespace MyLab.Log.Core;

/// <summary>
/// Named value attached to a log entry, a scope, or an exception.
/// </summary>
/// <param name="Name">Fact name.</param>
/// <param name="Value">Fact value.</param>
/// <param name="Level">
/// Minimum log level at which the fact is kept.
/// <see cref="LogLevel.None"/> keeps the fact at any level.
/// </param>
public record LogFact(string Name, object? Value, LogLevel Level = LogLevel.None);