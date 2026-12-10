using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;
using Spectre.Console;

var scenario = args.Length > 0 ? args[0] : "all";
if (args.Contains("ansi"))
{
    var console = AnsiConsole.Create(new AnsiConsoleSettings
    {
        Ansi = AnsiSupport.Yes,
        ColorSystem = ColorSystemSupport.TrueColor,
        Out = new AnsiConsoleOutput(Console.Out)
    });
    console.Profile.Width = 4096;
    AnsiConsole.Console = console;
}
Console.Title = scenario == "all" ? "MyLab.Log" : "MyLab.Log " + scenario;

var app = CreateApp(LogLevel.Debug);
var log = app.GetRequiredService<IFluentLogger<Program>>();

string owner = "John O.";
int quantity = 200;
bool isImportantClient = true;
TimeSpan elapsed = TimeSpan.FromSeconds(2);

Run("levels", Levels);
Run("facts", Facts);
Run("object", ObjectValue);
Run("exception", SimpleException);
Run("exception-facts", ExceptionFacts);
Run("aggregate", Aggregate);
Run("scope", Scope);
Run("serializable", Serializable);
Run("fact-level", FactLevel);

if (!Events.Known.Contains(scenario))
{
    Console.Error.WriteLine("Неизвестный пример. Допустимы: " + string.Join(", ", Events.Known));
    return 1;
}

return 0;

void Run(string name, Action write)
{
    if (scenario == "all" || scenario.Equals(name, StringComparison.OrdinalIgnoreCase))
        write();
}

void Levels()
{
    log.Action("Action completed").Write();
    log.Debug("Debug level message").Write();
    log.Warning("Warning!").Write();
    log.Error("An error occured").Write();
}

void Facts()
{
    log.Action("Order created")
        .WithId(Events.OrderCreated)
        .AndFactIs("order-id", "123-456")
        .AndFactIs("owner", owner)
        .AndFactIs(() => quantity > 100)
        .AndFactIs("Today is a good day")
        .AndConditionalFactIs("important-client", isImportantClient, () => quantity < 50)
        .AndConditionalFactIs("bulk-order", true, () => quantity > 100)
        .AndDebugFactIs("elapsed", elapsed)
        .Write();
}

void ObjectValue()
{
    var order = new Order
    (
        Guid.Parse("5ca7f9fe-9963-4d77-bec6-67f8f036e6e5"),
        new Client
        (
            Guid.Parse("3df0f09c-e3e6-43c3-a722-63c7681c7522"),
            "John O.",
            isImportantClient
        ),
        quantity,
        new DateTime(2026, 12, 10, 3, 28, 33, 472, DateTimeKind.Local),
        elapsed
    );

    log.Action("Order created")
        .WithId(Events.OrderCreated)
        .AndFactIs("order", order)
        .AndFactIs(() => quantity > 100)
        .AndFactIs("Today is a good day")
        .AndConditionalFactIs("important-client", isImportantClient, () => quantity < 50)
        .AndDebugFactIs("elapsed", elapsed)
        .Write();
}

void SimpleException()
{
    log.Error(CreateException())
        .AndFactIs("Today is a good day")
        .Write();
}

void ExceptionFacts()
{
    log.Error(CreateExceptionWithFacts())
        .AndFactIs("Today is a good day")
        .Write();
}

void Aggregate()
{
    log.Error(CreateAggregatedException())
        .AndFactIs("Today is a good day")
        .Write();
}

void Scope()
{
    try
    {
        using (log.BeginScope("context-1", "context-val-1"))
        using (log.Scope()
                   .AndFactIs("context-2", "context-val-2")
                   .Begin())
        {
            log.Action("Action completed").Write();

            throw new InvalidOperationException("Some thing wrong")
                .AndScopedFacts(log);
        }
    }
    catch (Exception e)
    {
        log.Error(e).Write();
    }
}

void Serializable()
{
    var orderRef = new OrderRef(1234, 2026);
    log.Action("Order created")
        .WithId(Events.OrderCreated)
        .AndFactIs("order", orderRef)
        .Write();
}

void FactLevel()
{
    using var filtered = CreateApp(LogLevel.Information);
    var filteredLog = filtered.GetRequiredService<IFluentLogger<Program>>();

    filteredLog.Action("Order created")
        .AndFactIs("order-id", "123-456")
        .AndDebugFactIs("elapsed", elapsed)
        .Write();

    filteredLog.Debug("Debug level message").Write();
}

ServiceProvider CreateApp(LogLevel minimumLevel) =>
    new ServiceCollection()
        .AddLogging(logging => logging
            .AddMyLabConsole()
            .ConfigureMyLabConsole(options =>
            {
                if (args.Contains("ansi"))
                    options.ColorBehavior = LoggerColorBehavior.Enabled;
            })
            .SetMinimumLevel(minimumLevel))
        .AddFluentLoggger()
        .BuildServiceProvider();

Exception CreateException()
{
    try
    {
        throw new InvalidOperationException("Some thing wrong - simple!");
    }
    catch (Exception e)
    {
        return e;
    }
}

Exception CreateExceptionWithFacts()
{
    try
    {
        throw new InvalidOperationException("Some thing with facts!", CreateException())
            .AndFactIs("Today is a good day")
            .AndConditionalFactIs("important-client", isImportantClient, () => quantity < 50)
            .AndDebugFactIs("elapsed", elapsed);
    }
    catch (Exception e)
    {
        return e;
    }
}

Exception CreateAggregatedException()
{
    var ex1 = CreateException();
    var ex2 = CreateExceptionWithFacts();

    return new AggregateException(ex1, ex2);
}

static class Events
{
    public static readonly EventId OrderCreated = new EventId(1000, "Order created");

    public static readonly string[] Known =
    [
        "all",
        "levels",
        "facts",
        "object",
        "exception",
        "exception-facts",
        "aggregate",
        "scope",
        "serializable",
        "fact-level"
    ];
}

record Order(Guid Id, Client Client, int Quantity, DateTime Created, TimeSpan Elapsed);

record Client(Guid Id, string Name, bool IsImportant);

record OrderRef(int OrderId, int Year) : ILogSerializable
{
    public string ToLogString() => $"{Year}-{OrderId}";
}
