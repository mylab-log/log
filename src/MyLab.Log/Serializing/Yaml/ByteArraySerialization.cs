using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace MyLab.Log.Serializing.Yaml
{
    class ByteArraySerialization(IEmitter emitter)
    {
        public string EmptyString { get; set; } = "[empty-bin]";
        public string TooLongStringPattern { get; set; } = "[binary >{0} bytes]";

        public long LengthLimit { get; set; } = 1024;

        public void Write(long length, Func<byte[]> binProvider)
        {
            if (length == 0)
            {
                emitter.Emit(new Scalar(EmptyString));
            }
            else
            {
                string strVal = length > LengthLimit
                    ? string.Format(TooLongStringPattern, LengthLimit)
                    : Convert.ToBase64String(binProvider());

                emitter.Emit(new Scalar(strVal));
            }
        }
    }
}