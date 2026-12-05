using Microsoft.Extensions.Logging;
using Moq;
using MyLab.Log.Fluent;

namespace UnitTests.Fluent;

public class FluentLoggerBehavior
{
    readonly ILogger _mockLogger = new Mock<ILogger>().Object;

    [Fact]
    public void ShouldCreateDebugExpression()
    {
        // Arrange
        const string message = "cache miss";

        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Debug(message);

        // Assert
        Assert.Same(_mockLogger, expression.Logger);
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Debug, expression.Level);
        Assert.Null(expression.Exception);
        Assert.Null(expression.EventId);
        Assert.Null(expression.Facts);
        Assert.Null(expression.Conditions);
    }

    [Fact]
    public void ShouldCreateActionExpression()
    {
        // Arrange
        const string message = "order saved";

        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Action(message);

        // Assert
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Information, expression.Level);
        Assert.Null(expression.Exception);
    }

    [Fact]
    public void ShouldCreateWarningWithoutException()
    {
        // Arrange
        const string message = "disk is slow";

        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Warning(message);

        // Assert
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Warning, expression.Level);
        Assert.Null(expression.Exception);
    }

    [Fact]
    public void ShouldAttachExceptionToWarning()
    {
        // Arrange
        const string message = "disk is slow";
        const string exceptionMessage = "timeout";

        var exception = new InvalidOperationException(exceptionMessage);
        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Warning(message, exception);

        // Assert
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Warning, expression.Level);
        Assert.NotNull(expression.Exception);
        Assert.Equal(exceptionMessage, expression.Exception.Message);
        Assert.Equal(exception.GetType().FullName, expression.Exception.Type);
    }

    [Fact]
    public void ShouldCreateErrorWithoutException()
    {
        // Arrange
        const string message = "disk offline";

        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Error(message);

        // Assert
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Error, expression.Level);
        Assert.Null(expression.Exception);
    }

    [Fact]
    public void ShouldAttachExceptionToError()
    {
        // Arrange
        const string message = "save failed";
        const string exceptionMessage = "disk offline";

        var exception = new InvalidOperationException(exceptionMessage);
        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Error(message, exception);

        // Assert
        Assert.Equal(message, expression.Message);
        Assert.Equal(LogLevel.Error, expression.Level);
        Assert.NotNull(expression.Exception);
        Assert.Equal(exceptionMessage, expression.Exception.Message);
        Assert.Equal(exception.GetType().FullName, expression.Exception.Type);
    }

    [Fact]
    public void ShouldUseExceptionMessageForError()
    {
        // Arrange
        const string exceptionMessage = "disk offline";

        var exception = new InvalidOperationException(exceptionMessage);
        var fluent = new FluentLogger(_mockLogger);

        // Act
        var expression = fluent.Error(exception);

        // Assert
        Assert.Equal(exceptionMessage, expression.Message);
        Assert.Equal(LogLevel.Error, expression.Level);
        Assert.NotNull(expression.Exception);
        Assert.Equal(exceptionMessage, expression.Exception.Message);
        Assert.Equal(exception.GetType().FullName, expression.Exception.Type);
    }
}
