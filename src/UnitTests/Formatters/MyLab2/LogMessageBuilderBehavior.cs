using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;

namespace UnitTests.Formatters.MyLab2;

public class LogMessageBuilderBehavior
{
    [Theory]
    [InlineData(LogLevel.Trace, "trce")]
    [InlineData(LogLevel.Debug, "dbug")]
    [InlineData(LogLevel.Information, "info")]
    [InlineData(LogLevel.Warning, "warn")]
    [InlineData(LogLevel.Error, "fail")]
    [InlineData(LogLevel.Critical, "crit")]
    public void ShouldPrintShortLevelName(LogLevel level, string token)
    {
        // Arrange
        var builder = CreateBuilder(level, "saved", new EventId(0), Colorizing.Disabled);

        // Act
        var text = builder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.Contains($"] {token}: [Sample] saved", text);
        Assert.DoesNotContain("[grey]", text);
    }

    [Fact]
    public void ShouldAppendEventIdAndShortCategory()
    {
        // Arrange
        var builder = CreateBuilder(
            LogLevel.Information,
            "saved",
            new EventId(7),
            Colorizing.Disabled,
            "UnitTests.Formatters.MyLab2.Sample");

        // Act
        var text = builder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.Matches(@"^\[\d{2}:\d{2}:\d{2}\.\d{3}\] info: \[Sample:7\] saved$", text);
    }

    [Fact]
    public void ShouldUseConfiguredTimestampFormat()
    {
        // Arrange
        var localDay = DateTimeOffset.Now.ToString("yyyy-MM-dd");
        var utcDay = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd");
        var localBuilder = CreateBuilder(
            LogLevel.Information,
            "saved",
            new EventId(0),
            Colorizing.Disabled,
            timestampFormat: "yyyy-MM-dd");
        var utcBuilder = CreateBuilder(
            LogLevel.Information,
            "saved",
            new EventId(0),
            Colorizing.Disabled,
            timestampFormat: "yyyy-MM-dd",
            useUtcTimestamp: true);

        // Act
        var localText = localBuilder.Build(LogLevel.Trace, null, out _);
        var utcText = utcBuilder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.StartsWith($"[{localDay}] ", localText);
        Assert.StartsWith($"[{utcDay}] ", utcText);
    }

    [Fact]
    public void ShouldColorizeHeaderAndEscapeMessage()
    {
        // Arrange
        var builder = CreateBuilder(LogLevel.Warning, "see [docs]", new EventId(0), new Colorizing(true));

        // Act
        var text = builder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.Contains("[grey]", text);
        Assert.Contains("[bold yellow on black]warn[/]", text);
        Assert.Contains("[white]see [[docs]][/]", text);
    }

    [Fact]
    public void ShouldKeepMessageOnOneLine()
    {
        // Arrange
        var builder = CreateBuilder(LogLevel.Information, "first\nsecond", new EventId(0), Colorizing.Disabled);

        // Act
        var text = builder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.Contains("first second", text);
        Assert.DoesNotContain("\nsecond", text);
    }

    [Fact]
    public void ShouldInlineShortFacts()
    {
        // Arrange
        var state = new LogState("saved");
        state.Properties.Facts.Add(new LogFact("user", "ann"));
        state.Properties.Facts.Add(new LogFact("city", "rome"));
        var builder = CreateBuilder(state, Colorizing.Disabled);

        // Act
        var text = builder.Build(LogLevel.Trace, null, out var captured);

        // Assert
        Assert.Contains("saved [user=\"ann\", city=\"rome\"]", text);
        Assert.DoesNotContain("Facts:", text);
        Assert.Equal(2, captured.Properties.Facts.Count);
    }

    [Fact]
    public void ShouldWriteUnsupportedFactsAsYaml()
    {
        // Arrange
        var state = new LogState("saved");
        state.Properties.Facts.Add(new LogFact("order", new Order(10)));
        var builder = CreateBuilder(state, Colorizing.Disabled);

        // Act
        var text = builder.Build(LogLevel.Trace, null, out _);

        // Assert
        Assert.Contains("saved", text);
        Assert.Contains("order:", text);
        Assert.Contains("Id: 10", text);
    }

    [Fact]
    public void ShouldOmitYamlDetailsAndKeepThemInState()
    {
        // Arrange
        var state = new LogState("saved");
        state.Properties.Facts.Add(new LogFact("order", new Order(10)));
        var options = new MyLabLogOptions { OmitDetails = true };
        var builder = CreateBuilder(state, Colorizing.Disabled, options);

        // Act
        var text = builder.Build(LogLevel.Trace, null, out var captured);

        // Assert
        Assert.Contains("saved", text);
        Assert.DoesNotContain("order:", text);
        Assert.DoesNotContain("Id:", text);
        Assert.Single(captured.Properties.Facts);
    }

    [Fact]
    public void ShouldRejectLogLevelNone()
    {
        // Arrange
        var builder = CreateBuilder(LogLevel.None, "saved", new EventId(0), Colorizing.Disabled);

        // Act
        var error = Record.Exception(() => builder.Build(LogLevel.Trace, null, out _));

        // Assert
        Assert.IsType<IndexOutOfRangeException>(error);
    }

    static LogMessageBuilder<string> CreateBuilder(
        LogLevel level,
        string message,
        EventId eventId,
        Colorizing colorizing,
        string category = "Sample",
        string? timestampFormat = null,
        bool useUtcTimestamp = false)
    {
        var entry = new LogEntry<string>(level, category, eventId, message, null, (state, _) => state);
        var options = new MyLabLogOptions
        {
            TimestampFormat = timestampFormat,
            UseUtcTimestamp = useUtcTimestamp
        };

        return new LogMessageBuilder<string>(entry, options, colorizing);
    }

    static LogMessageBuilder<LogState> CreateBuilder(LogState state, Colorizing colorizing, MyLabLogOptions? options = null)
    {
        var entry = new LogEntry<LogState>(
            LogLevel.Information,
            "Sample",
            new EventId(0),
            state,
            null,
            (value, _) => value.Message);

        return new LogMessageBuilder<LogState>(entry, options ?? new MyLabLogOptions(), colorizing);
    }

    sealed record Order(int Id);
}
