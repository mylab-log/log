namespace MyLab.Log.Fluent;

public interface IFluentLogger
{
    FluentLogExpression Debug(string message);
    FluentLogExpression Action(string message);
    FluentLogExpression Warning(string message, Exception? reasonException = null);
    FluentLogExpression Error(string message, Exception? reasonException = null);
    FluentLogExpression Error(Exception reasonException);
}

public interface IFluentLogger<TCat> : IFluentLogger; 