using System.Reflection;

namespace MyLab.Log.Serializing.Yaml
{
    static class PropertyExceptionFormatter
    {
        public static string ExceptionToString(Exception exception)
        {
            var targetException = (exception is TargetInvocationException
                ? exception.InnerException
                : exception
                ) ?? exception;

            return $"[({targetException.GetType().Name}) {targetException.Message}]";
        }
    }
}
