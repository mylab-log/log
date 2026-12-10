using Microsoft.Extensions.Logging;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Logging;

namespace UnitTests.Logging;

public class LoggerFilterLevelSelectorBehavior
{
    [Fact]
    public void ShouldUseMinimumLevelWhenNoRuleMatches()
    {
        // Arrange
        var options = new LoggerFilterOptions { MinLevel = LogLevel.Warning };
        options.Rules.Add(new LoggerFilterRule("Console", "App.Orders", LogLevel.Trace, null));

        // Act
        var level = LoggerFilterLevelSelector.Select(options, "App.Orders");

        // Assert
        Assert.Equal(LogLevel.Warning, level);
    }

    [Fact]
    public void ShouldPreferLongerCategoryOverShorterOne()
    {
        // Arrange
        var options = new LoggerFilterOptions { MinLevel = LogLevel.Error };
        options.Rules.Add(new LoggerFilterRule(null, "App", LogLevel.Warning, null));
        options.Rules.Add(new LoggerFilterRule(null, "App.Orders", LogLevel.Debug, null));

        // Act
        var level = LoggerFilterLevelSelector.Select(options, "App.Orders.Checkout");

        // Assert
        Assert.Equal(LogLevel.Debug, level);
    }

    [Fact]
    public void ShouldMatchCategoryCaseInsensitively()
    {
        // Arrange
        var options = new LoggerFilterOptions { MinLevel = LogLevel.None };
        options.Rules.Add(new LoggerFilterRule(null, "app.orders", LogLevel.Information, null));

        // Act
        var level = LoggerFilterLevelSelector.Select(options, "App.Orders");

        // Assert
        Assert.Equal(LogLevel.Information, level);
    }

    [Fact]
    public void ShouldMatchSingleWildcard()
    {
        // Arrange
        var options = new LoggerFilterOptions { MinLevel = LogLevel.None };
        options.Rules.Add(new LoggerFilterRule(null, "App.*.Checkout", LogLevel.Debug, null));

        // Act
        var matched = LoggerFilterLevelSelector.Select(options, "App.Orders.Checkout");
        var missed = LoggerFilterLevelSelector.Select(options, "App.Orders.Payment");

        // Assert
        Assert.Equal(LogLevel.Debug, matched);
        Assert.Equal(LogLevel.None, missed);
    }

    [Fact]
    public void ShouldRejectCategoryRuleWithTwoWildcards()
    {
        // Arrange
        var options = new LoggerFilterOptions();
        options.Rules.Add(new LoggerFilterRule(null, "App.*.*", LogLevel.Debug, null));

        // Act
        var error = Record.Exception(() => LoggerFilterLevelSelector.Select(options, "App.Orders.Checkout"));

        // Assert
        var invalid = Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("A logging category rule can contain only one wildcard.", invalid.Message);
    }

    [Fact]
    public void ShouldApplyMyLabAliasAndFullProviderName()
    {
        // Arrange
        var aliasOptions = new LoggerFilterOptions { MinLevel = LogLevel.Warning };
        aliasOptions.Rules.Add(new LoggerFilterRule("MyLab", "App.Orders", LogLevel.Debug, null));

        var fullNameOptions = new LoggerFilterOptions { MinLevel = LogLevel.Warning };
        fullNameOptions.Rules.Add(new LoggerFilterRule(
            typeof(MyLabConsoleLoggerProvider).FullName,
            "App.Orders",
            LogLevel.Trace,
            null));

        // Act
        var aliasLevel = LoggerFilterLevelSelector.Select(aliasOptions, "App.Orders");
        var fullNameLevel = LoggerFilterLevelSelector.Select(fullNameOptions, "App.Orders");

        // Assert
        Assert.Equal(LogLevel.Debug, aliasLevel);
        Assert.Equal(LogLevel.Trace, fullNameLevel);
    }

    [Fact]
    public void ShouldPreferProviderRuleOverCategoryOnlyRule()
    {
        // Arrange
        var options = new LoggerFilterOptions { MinLevel = LogLevel.None };
        options.Rules.Add(new LoggerFilterRule(null, "App.Orders.Checkout", LogLevel.Debug, null));
        options.Rules.Add(new LoggerFilterRule("MyLab", null, LogLevel.Warning, null));

        // Act
        var level = LoggerFilterLevelSelector.Select(options, "App.Orders.Checkout");

        // Assert
        Assert.Equal(LogLevel.Warning, level);
    }
}
