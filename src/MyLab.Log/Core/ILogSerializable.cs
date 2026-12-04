namespace MyLab.Log.Core
{
    /// <summary>
    /// Provides log string
    /// </summary>
    public interface ILogSerializable
    {
        /// <summary>
        /// Gets object representation for log
        /// </summary>
        string ToLogString();
    }
}