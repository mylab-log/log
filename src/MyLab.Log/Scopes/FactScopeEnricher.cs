using MyLab.Log.Core;

namespace MyLab.Log.Scopes;

class FactScopeEnricher : IScopeEnricher
{
    public void Enrich(IEnumerable<object> scopes, LogState logState)
    {
        foreach (var scope in scopes)
        {
            if (scope is LogFacts facts)
            {
                ((logState.Properties ??= new LogStateProperties()).Facts ??= new LogFacts()).AddFacts(facts);
            }
        }
    }
}