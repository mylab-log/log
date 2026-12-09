using MyLab.Log.Core;
using MyLab.Log.Serializing.Yaml;

namespace UnitTests.Serializing.Yaml;

public class SpectreMarkupEmitterBehavior
{
    [Fact]
    public void ShouldColorFirstMappingValueApartFromNextKey()
    {
        // Arrange
        var serializer = new YamlSerializer(new Colorizing(true));
        var value = new Sample(10, 20);

        // Act
        var yaml = serializer.Serialize(value);

        // Assert
        Assert.Contains("[bold cyan]Id:[/]", yaml);
        Assert.Contains("[yellow] 10[/]", yaml);
        Assert.Contains("[yellow] 20[/]", yaml);
        Assert.Matches(@"\[bold cyan\](\r\n|\n)Value:\[/\]", yaml);
        Assert.DoesNotContain("Id: 10", yaml);
    }

    sealed record Sample(int Id, int Value);
}
