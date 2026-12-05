using Microsoft.Extensions.Logging;

namespace MyLab.Log.Fluent;

class FluentLogger(ILogger logger) : IFluentLogger
{
    public FluentLogExpression Debug(string message) => new (logger, message, LogLevel.Debug);

    public FluentLogExpression Action(string message) => new(logger, message, LogLevel.Information);

    public FluentLogExpression Warning(string message, Exception? reasonException = null) 
        => new(logger, message, LogLevel.Warning, reasonException);

    public FluentLogExpression Error(string message, Exception? reasonException = null)
        => new(logger, message, LogLevel.Error, reasonException);

    public FluentLogExpression Error(Exception reasonException)
        => new(logger, reasonException.Message, LogLevel.Error, reasonException);
}

class FluentLogger<TCat>(ILogger<TCat> logger) : FluentLogger(logger);