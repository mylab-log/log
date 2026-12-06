using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using MyLab.Log.Core;
using MyLab.Log.Fluent;
using Xunit.Abstractions;

namespace UnitTests.Fluent;

public partial class FluentLoggerBehavior(ITestOutputHelper output)
{
    [Fact]
    public void ShouldThrowWhenScopeProviderIsNotAvailable()
    {
        // Arrange
        var scopeProviderAccessorMock = new Mock<IScopeProviderAccessor>();
        var services = CreateServices();
        services.AddSingleton(scopeProviderAccessorMock.Object);
        var sp = services.BuildServiceProvider();

        var fluent = sp.GetRequiredService<IFluentLogger<FluentLoggerBehavior>>();

        // Act
        var error = Record.Exception(fluent.GetCurrentScope);

        // Assert
        var invalid = Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("Scope provider is not available", invalid.Message);
    }

    [Fact]
    public void ShouldReturnEmptyScopeWhenNothingIsOpen()
    {
        // Arrange
        var fluent = CreateLogger();

        // Act
        var facts = fluent.GetCurrentScope();

        // Assert
        Assert.NotNull(facts);
        Assert.Empty(facts);
    }

    [Fact]
    public void ShouldOpenScopeWithNamedFact()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var fluent = CreateLogger();
        using var scope = fluent.BeginScope(factName, factValue);

        // Act
        var facts = fluent.GetCurrentScope();

        var fact = facts.SingleOrDefault();

        // Assert
        Assert.NotNull(scope);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(factName, factValue), fact);
    }

    [Fact]
    public void ShouldOpenScopeWithFactsInArgumentOrder()
    {
        // Arrange
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var user = new LogFact(userName, userValue, LogLevel.Warning);
        var city = new LogFact(cityName, cityValue, LogLevel.Debug);
        
        var fluent = CreateLogger();
        using var scope = fluent.BeginScope(user, city);

        // Act
        var facts = fluent.GetCurrentScope().ToArray();

        // Assert
        Assert.NotNull(scope);
        Assert.Equal(new[] { user, city }, facts);
    }

    [Fact]
    public void ShouldReturnOuterScopeFactsBeforeInner()
    {
        // Arrange
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var fluent = CreateLogger();
        using var outer = fluent.BeginScope(userName, userValue);
        using var inner = fluent.BeginScope(cityName, cityValue);

        // Act
        var facts = fluent.GetCurrentScope().ToArray();

        // Assert
        Assert.Equal(
            new[]
            {
                new LogFact(userName, userValue),
                new LogFact(cityName, cityValue)
            },
            facts);
    }

    [Fact]
    public void ShouldRemoveFactsWhenScopeEnds()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var fluent = CreateLogger();
        var scope = fluent.BeginScope(factName, factValue);

        // Act
        scope.Dispose();

        var facts = fluent.GetCurrentScope();

        // Assert
        Assert.Empty(facts);
    }

    [Fact]
    public void ShouldIgnoreScopeThatIsNotFactCollection()
    {
        // Arrange
        const string scopeText = "plain text";

        var fluent = (FluentLogger)CreateLogger();
        using var scope = fluent.UnderlineLogger.BeginScope(scopeText);

        // Act
        var facts = fluent.GetCurrentScope();

        // Assert
        Assert.NotNull(scope);
        Assert.Empty(facts);
    }
}
