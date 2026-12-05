namespace MyLab.Log.Fluent;

public class ConditionCollection : List<string>
{
    public ConditionCollection()
    {
        
    }

    public ConditionCollection(IEnumerable<string> initial)
        :base(initial)
    {
        
    }
}