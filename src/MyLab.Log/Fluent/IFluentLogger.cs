using MyLab.Log.Core;

namespace MyLab.Log.Fluent;

/// <summary>
/// Builds log entries, scopes, and exception descriptions.
/// </summary>
public interface IFluentLogger
{
    /// <summary>
    /// Starts a log entry at <see cref="Microsoft.Extensions.Logging.LogLevel.Debug"/>.
    /// </summary>
    /// <param name="message">Entry text.</param>
    FluentLogExpression Debug(string message);

    /// <summary>
    /// Starts a log entry at <see cref="Microsoft.Extensions.Logging.LogLevel.Information"/>.
    /// </summary>
    /// <param name="message">Entry text.</param>
    FluentLogExpression Action(string message);

    /// <summary>
    /// Starts a log entry at <see cref="Microsoft.Extensions.Logging.LogLevel.Warning"/>.
    /// </summary>
    /// <param name="message">Entry text.</param>
    /// <param name="reasonException">Exception to attach. Omitted when <see langword="null"/>.</param>
    FluentLogExpression Warning(string message, Exception? reasonException = null);

    /// <summary>
    /// Starts a log entry at <see cref="Microsoft.Extensions.Logging.LogLevel.Error"/>.
    /// </summary>
    /// <param name="message">Entry text.</param>
    /// <param name="reasonException">Exception to attach. Omitted when <see langword="null"/>.</param>
    FluentLogExpression Error(string message, Exception? reasonException = null);

    /// <summary>
    /// Starts an error entry whose text is <see cref="Exception.Message"/>.
    /// </summary>
    /// <param name="reasonException">Exception to attach.</param>
    FluentLogExpression Error(Exception reasonException);

    /// <summary>
    /// Starts a scope that can collect facts before it is opened.
    /// </summary>
    FluentScopeExpression Scope();

    /// <summary>
    /// Opens a scope that contains one fact.
    /// </summary>
    /// <param name="factName">Fact name.</param>
    /// <param name="factValue">Fact value.</param>
    IDisposable BeginScope(string factName, object? factValue);

    /// <summary>
    /// Opens a scope that contains the given facts, in the same order.
    /// </summary>
    /// <param name="fact">First fact.</param>
    /// <param name="facts">Facts that follow <paramref name="fact"/>.</param>
    IDisposable BeginScope(LogFact fact, params LogFact[] facts);

    /// <summary>
    /// Returns facts from the scopes open on the current async flow.
    /// </summary>
    LogFactCollection GetCurrentScope();
}

/// <summary>
/// <see cref="IFluentLogger"/> bound to <see cref="Microsoft.Extensions.Logging.ILogger{TCategoryName}"/> of <typeparamref name="TCat"/>.
/// </summary>
/// <typeparam name="TCat">Category type.</typeparam>
public interface IFluentLogger<TCat> : IFluentLogger; 