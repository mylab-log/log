using MyLab.Log.ExceptionModel;

namespace UnitTests.ExceptionModel;

public class ExceptionDescriptionBehavior
{
    [Fact]
    public void ShouldMapSimpleException()
    {
        // Arrange
        const string message = "plain failure";

        var exception = TestTools.Capture(() => throw new InvalidOperationException(message));

        // Act
        var dto = ExceptionDescription.Create(exception);

        // Assert
        Assert.Equal(message, dto.Message);
        Assert.Equal(exception.GetType().FullName, dto.Type);
        Assert.Equal(exception.StackTrace, dto.StackTrace);
        Assert.Null(dto.Inner);
        Assert.Null(dto.Aggregated);
        Assert.Null(dto.Facts);
        Assert.False(string.IsNullOrWhiteSpace(dto.Hash));
    }

    [Fact]
    public void ShouldMapInnerException()
    {
        // Arrange
        const string outerMessage = "outer failure";
        const string innerMessage = "inner failure";

        var inner = TestTools.Capture(() => throw new ArgumentException(innerMessage));
        var exception = TestTools.Capture(() => throw new InvalidOperationException(outerMessage, inner));

        // Act
        var dto = ExceptionDescription.Create(exception);

        var innerDto = dto.Inner;

        // Assert
        Assert.Equal(outerMessage, dto.Message);
        Assert.Equal(exception.GetType().FullName, dto.Type);
        Assert.Equal(exception.StackTrace, dto.StackTrace);
        Assert.Null(dto.Aggregated);
        Assert.NotNull(innerDto);
        Assert.Equal(innerMessage, innerDto.Message);
        Assert.Equal(inner.GetType().FullName, innerDto.Type);
        Assert.Equal(inner.StackTrace, innerDto.StackTrace);
        Assert.Null(innerDto.Inner);
        Assert.Null(innerDto.Aggregated);
    }

    [Fact]
    public void ShouldMapAggregateException()
    {
        // Arrange
        const string firstMessage = "one";
        const string secondMessage = "two";

        var first = (InvalidOperationException)TestTools.Capture(() => throw new InvalidOperationException(firstMessage));
        var second = (ArgumentException)TestTools.Capture(() => throw new ArgumentException(secondMessage));
        var exception = (AggregateException)TestTools.Capture(() => throw new AggregateException(first, second));

        // Act
        var dto = ExceptionDescription.Create(exception);

        var aggregated = dto.Aggregated;
        var inner = dto.Inner;

        // Assert
        Assert.Equal(exception.Message, dto.Message);
        Assert.Equal(exception.GetType().FullName, dto.Type);
        Assert.Equal(exception.StackTrace, dto.StackTrace);
        Assert.NotNull(aggregated);
        Assert.Equal(2, aggregated.Length);
        Assert.Equal(firstMessage, aggregated[0].Message);
        Assert.Equal(first.GetType().FullName, aggregated[0].Type);
        Assert.Equal(first.StackTrace, aggregated[0].StackTrace);
        Assert.Null(aggregated[0].Inner);
        Assert.Equal(secondMessage, aggregated[1].Message);
        Assert.Equal(second.GetType().FullName, aggregated[1].Type);
        Assert.Equal(second.StackTrace, aggregated[1].StackTrace);
        Assert.Null(aggregated[1].Inner);
        Assert.NotNull(inner);
        Assert.Equal(firstMessage, inner.Message);
        Assert.Equal(first.GetType().FullName, inner.Type);
        Assert.Equal(first.StackTrace, inner.StackTrace);
    }

    [Fact]
    public void ShouldKeepOriginalMessageWhenCalculatingHash()
    {
        // Arrange
        const string message = "Order 'A-1' failed for user \"ann\" after 3 attempts";
        const string stackTrace = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";

        var exception = new ExceptionWithStackTrace(message, stackTrace);

        // Act
        var dto = ExceptionDescription.Create(exception);

        // Assert
        Assert.Equal(message, dto.Message);
    }

    [Fact]
    public void ShouldKeepSameHashWhenOnlyLineNumbersDiffer()
    {
        // Arrange
        const string message = "Order failed";
        const string line10 =
            "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10\r\n" +
            "   at MyApp.Program.Main() in D:\\src\\Program.cs:line 4";
        const string line250 =
            "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 250\r\n" +
            "   at MyApp.Program.Main() in D:\\src\\Program.cs:line 90";

        var first = new ExceptionWithStackTrace(message, line10);
        var second = new ExceptionWithStackTrace(message, line250);

        // Act
        var firstHash = ExceptionDescription.Create(first).Hash;
        var secondHash = ExceptionDescription.Create(second).Hash;

        // Assert
        Assert.Equal(firstHash, secondHash);
    }

    [Fact]
    public void ShouldKeepSameHashWhenOnlyDigitsDiffer()
    {
        // Arrange
        const string stackTrace = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";
        const string threeAttempts = "Failed after 3 attempts";
        const string fortyEightAttempts = "Failed after 48 attempts";

        var three = new ExceptionWithStackTrace(threeAttempts, stackTrace);
        var fortyEight = new ExceptionWithStackTrace(fortyEightAttempts, stackTrace);

        // Act
        var threeHash = ExceptionDescription.Create(three).Hash;
        var fortyEightHash = ExceptionDescription.Create(fortyEight).Hash;

        // Assert
        Assert.Equal(threeHash, fortyEightHash);
    }

    [Fact]
    public void ShouldKeepSameHashWhenOnlyApostropheTextDiffers()
    {
        // Arrange
        const string stackTrace = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";
        const string ann = "User 'ann' was not found";
        const string bob = "User 'bob' was not found";

        var annException = new ExceptionWithStackTrace(ann, stackTrace);
        var bobException = new ExceptionWithStackTrace(bob, stackTrace);

        // Act
        var annHash = ExceptionDescription.Create(annException).Hash;
        var bobHash = ExceptionDescription.Create(bobException).Hash;

        // Assert
        Assert.Equal(annHash, bobHash);
    }

    [Fact]
    public void ShouldKeepSameHashWhenOnlyQuotedTextDiffers()
    {
        // Arrange
        const string stackTrace = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";
        const string ann = "User \"ann\" was not found";
        const string bob = "User \"bob\" was not found";

        var annException = new ExceptionWithStackTrace(ann, stackTrace);
        var bobException = new ExceptionWithStackTrace(bob, stackTrace);

        // Act
        var annHash = ExceptionDescription.Create(annException).Hash;
        var bobHash = ExceptionDescription.Create(bobException).Hash;

        // Assert
        Assert.Equal(annHash, bobHash);
    }

    [Fact]
    public void ShouldChangeHashWhenStackFrameDiffers()
    {
        // Arrange
        const string message = "Order failed";
        const string runFrame = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";
        const string stopFrame = "   at MyApp.Worker.Stop() in D:\\src\\Worker.cs:line 10";

        var run = new ExceptionWithStackTrace(message, runFrame);
        var stop = new ExceptionWithStackTrace(message, stopFrame);

        // Act
        var runHash = ExceptionDescription.Create(run).Hash;
        var stopHash = ExceptionDescription.Create(stop).Hash;

        // Assert
        Assert.NotEqual(runHash, stopHash);
    }

    [Fact]
    public void ShouldChangeHashWhenMessageTextDiffers()
    {
        // Arrange
        const string stackTrace = "   at MyApp.Worker.Run() in D:\\src\\Worker.cs:line 10";
        const string failed = "Order failed";
        const string passed = "Order passed";

        var failedException = new ExceptionWithStackTrace(failed, stackTrace);
        var passedException = new ExceptionWithStackTrace(passed, stackTrace);

        // Act
        var failedHash = ExceptionDescription.Create(failedException).Hash;
        var passedHash = ExceptionDescription.Create(passedException).Hash;

        // Assert
        Assert.NotEqual(failedHash, passedHash);
    }

    [Fact]
    public void ShouldKeepSameHashWhenInnerExceptionMatches()
    {
        // Arrange
        const string outerMessage = "outer";
        const string innerMessage = "left";

        var left = new InvalidOperationException(outerMessage, new ArgumentException(innerMessage));
        var same = new InvalidOperationException(outerMessage, new ArgumentException(innerMessage));

        // Act
        var leftHash = ExceptionDescription.Create(left).Hash;
        var sameHash = ExceptionDescription.Create(same).Hash;

        // Assert
        Assert.Equal(leftHash, sameHash);
    }

    [Fact]
    public void ShouldChangeHashWhenInnerExceptionDiffers()
    {
        // Arrange
        const string outerMessage = "outer";
        const string leftMessage = "left";
        const string rightMessage = "right";

        var left = new InvalidOperationException(outerMessage, new ArgumentException(leftMessage));
        var right = new InvalidOperationException(outerMessage, new ArgumentException(rightMessage));

        // Act
        var leftHash = ExceptionDescription.Create(left).Hash;
        var rightHash = ExceptionDescription.Create(right).Hash;

        // Assert
        Assert.NotEqual(leftHash, rightHash);
    }

    [Fact]
    public void ShouldKeepSameHashWhenAggregatedExceptionsMatch()
    {
        // Arrange
        const string sharedMessage = "same";
        const string detailMessage = "left";

        var left = new StableAggregateException(
            new InvalidOperationException(sharedMessage),
            new ArgumentException(detailMessage));
        var same = new StableAggregateException(
            new InvalidOperationException(sharedMessage),
            new ArgumentException(detailMessage));

        // Act
        var leftHash = ExceptionDescription.Create(left).Hash;
        var sameHash = ExceptionDescription.Create(same).Hash;

        // Assert
        Assert.Equal(leftHash, sameHash);
    }

    [Fact]
    public void ShouldChangeHashWhenAggregatedExceptionDiffers()
    {
        // Arrange
        const string sharedMessage = "same";
        const string leftMessage = "left";
        const string rightMessage = "right";

        var left = new StableAggregateException(
            new InvalidOperationException(sharedMessage),
            new ArgumentException(leftMessage));
        var right = new StableAggregateException(
            new InvalidOperationException(sharedMessage),
            new ArgumentException(rightMessage));

        // Act
        var leftHash = ExceptionDescription.Create(left).Hash;
        var rightHash = ExceptionDescription.Create(right).Hash;

        // Assert
        Assert.NotEqual(leftHash, rightHash);
    }

    sealed class ExceptionWithStackTrace : Exception
    {
        readonly string? _stackTrace;

        public ExceptionWithStackTrace(string message, string? stackTrace)
            : base(message)
        {
            _stackTrace = stackTrace;
        }

        public override string? StackTrace => _stackTrace;
    }

    sealed class StableAggregateException : AggregateException
    {
        public StableAggregateException(params Exception[] innerExceptions)
            : base("aggregate", innerExceptions)
        {
        }

        public override string Message => "aggregate";
    }
}
