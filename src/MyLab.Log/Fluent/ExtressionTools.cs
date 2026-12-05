using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace MyLab.Log.Fluent;

static class ExtressionTools
{
    public static string ExpressionToString(Expression<Func<bool>> expression)
    {
        if (expression == null) throw new ArgumentNullException(nameof(expression));

        string conditionState;

        try
        {
            conditionState = expression.Compile()().ToString();
        }
        catch (Exception e)
        {
            conditionState = $"[Exception has thrown: '{e.GetBaseException().Message}']";
        }

        return $"'{ExpressionToOriginalString(expression)}' is {conditionState}";
    }

    static string ExpressionToOriginalString(Expression expression)
    {
        if (expression == null) throw new ArgumentNullException(nameof(expression));

        string expressionString = expression.ToString();
        string originalString = Regex.Replace(expressionString,
            @"(^\(\) \=\> \()|(value\([a-zA-Z0-9\.]+\+\<\>c__DisplayClass[\d_]+\)\.)|(\)$)",
            String.Empty);

        return originalString;
    }
}