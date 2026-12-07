using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;

var app = new ServiceCollection()
    .AddLogging(l => l
        .AddMyLabConsole()
        .SetMinimumLevel(LogLevel.Debug))
    .AddFluentLoggger()
    .BuildServiceProvider();

var log = app.GetRequiredService<IFluentLogger<Program>>();

log.Action("Action completed").Write();
log.Debug("Debug level message").Write();
log.Warning("Warning!").Write();
log.Error("An error occured").Write();


string owner = "John O.";
int quantity = 200;
bool isImportantClient = true;
TimeSpan elapsed = TimeSpan.FromSeconds(2);

log.Action("Order created")
    .WithId(Events.OrderCreated)
    .AndFactIs("order-id", "123-456")
    .AndFactIs("owner", owner)
    .AndFactIs(() => quantity > 100)
    .AndFactIs("Today is a good day")
    .AndConditionalFactIs("important-client", isImportantClient, () => quantity < 50)
    .AndDebugFactIs("elapsed", elapsed)
    .Write();

var order = new Order
(
    Guid.NewGuid(),
    new Client
    (
        Guid.NewGuid(),
        "John O.",
        isImportantClient
    ),
    quantity,
    DateTime.Now,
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

log.Error(CreateException())
    .AndFactIs("Today is a good day")
    .Write();

log.Error(CreateExceptionWithFacts())
    .AndFactIs("Today is a good day")
    .Write();

log.Error(CreateAggregatedException())
    .AndFactIs("Today is a good day")
    .Write();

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

var orderRef = new OrderRef(1234, DateTime.Now.Year);
log.Action("Order created")
    .WithId(Events.OrderCreated)
    .AndFactIs("order", orderRef)
    .Write();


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
    public static readonly EventId OrderCreated = new EventId(1000, "Order crated");
}

record Order(Guid Id, Client Client, int Quantity, DateTime Created, TimeSpan Elapsed);

record Client(Guid Id, string Name, bool IsImportant);

record OrderRef(int OrderId, int Year) : ILogSerializable
{
    public string ToLogString() => $"{Year}-{OrderId}";
}