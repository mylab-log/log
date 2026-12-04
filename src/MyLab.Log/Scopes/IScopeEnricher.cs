using MyLab.Log.Core;

namespace MyLab.Log.Scopes;

interface IScopeEnricher
{
    void Enrich(IEnumerable<object> scopes, LogState logState);
}