using System.Security.Cryptography;
using System.Text;
using MyLab.Log.Core;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace MyLab.Log.ExceptionModel
{
    /// <summary>
    /// Exception log model
    /// </summary>
    public class ExceptionDescription : IYamlConvertible
    {
        /// <summary>
        /// Message
        /// </summary>
        public required string Message { get; init; }
        /// <summary>
        /// Contains exception hash 
        /// </summary>
        /// <remarks>
        /// If dto created based on exception object then this property value calculated automatically based on message (digits and text in apostrophes or quotes are ignored), type and stacktrace (without line numbers) of this exception and of its aggregated and inner exceptions
        /// </remarks>
        public string? Hash { get; private set; }
        /// <summary>
        /// Exception facts
        /// </summary>
        public LogFactCollection? Facts { get; set; }
        /// <summary>
        /// .NET type
        /// </summary>
        public string? Type { get; set; }
        /// <summary>
        /// Stack trace
        /// </summary>
        public string? StackTrace { get; set; }
        /// <summary>
        /// Array of aggregated exceptions when origin exception is <see cref="AggregateException"/>
        /// </summary>
        public ExceptionDescription[]? Aggregated { get; set; }
        /// <summary>
        /// Inner exception
        /// </summary>
        public ExceptionDescription? Inner { get; set; }

        /// <summary>
        /// Creates <see cref="ExceptionDescription"/> from <see cref="Exception"/>
        /// </summary>
        public static ExceptionDescription Create(Exception e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            var dto = new ExceptionDescription
            {
                Message = e.Message,
                StackTrace = e.StackTrace,
                Type = e.GetType().FullName
            };

            if (e is AggregateException ae)
                dto.Aggregated = ae.InnerExceptions.Select(Create).ToArray();

            if (e.InnerException != null)
                dto.Inner = Create(e.InnerException);

            var eLogData = new ExceptionLogData(e);
            var exceptionFacts = eLogData.GetFacts();
            if (exceptionFacts != null)
                dto.Facts = [.. exceptionFacts];

            dto.Hash = CalcHash(dto);

            return dto;
        }

        /// <summary>
        /// Implicit operator for casting an <see cref="Exception"/> into <see cref="ExceptionDescription"/>
        /// </summary>
        /// <param name="e"></param>
        public static implicit operator ExceptionDescription?(Exception? e)
        {
            if (e == null) return null;
            return Create(e);
        }

        private static string CalcHash(ExceptionDescription description)
        {
            var traceDataBuilder = new StringBuilder(NormalizeMessage(description.Message));

            if (description.Type != null) traceDataBuilder.AppendLine(description.Type);
            if (description.StackTrace != null)
            {
                var normStackTrace = string.Join("", description.StackTrace.Split('\n').Select(s =>
                {
                    var tmp = s.Trim();
                    int lineMarkerPos = tmp.LastIndexOf(":line", StringComparison.InvariantCulture);

                    return lineMarkerPos >= 0
                        ? tmp.Remove(lineMarkerPos)
                        : tmp;
                }));

                traceDataBuilder.AppendLine(normStackTrace);
            }

            if (description.Aggregated != null)
            {
                string aggregatedTraces = string.Join(" ", description.Aggregated.Select(e => e.Hash).Where(t => t != null));
                traceDataBuilder.AppendLine(aggregatedTraces);
            }

            if (description.Inner != null) traceDataBuilder.AppendLine(description.Inner.Hash);

            var bin = Encoding.UTF8.GetBytes(traceDataBuilder.ToString());
            var md5 = MD5.Create();

            var binHash = md5.ComputeHash(bin);

            return BitConverter.ToString(binHash).Replace("-", "").ToLower();
        }

        static string NormalizeMessage(string message)
        {
            var normalized = new StringBuilder(message.Length);

            for (var i = 0; i < message.Length; i++)
            {
                var current = message[i];
                if (current is '\'' or '"')
                {
                    normalized.Append(current);
                    var closing = message.IndexOf(current, i + 1);
                    if (closing < 0)
                        continue;

                    normalized.Append(current);
                    i = closing;
                    continue;
                }

                if (current is >= '0' and <= '9')
                    continue;

                normalized.Append(current);
            }

            return normalized.ToString();
        }

        /// <summary>
        /// Reading this description from YAML is not supported.
        /// </summary>
        void IYamlConvertible.Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Writes the description as a YAML mapping.
        /// </summary>
        void IYamlConvertible.Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
        {
            emitter.Emit(new MappingStart(null, null, false, MappingStyle.Block));

            emitter.Emit(new Scalar(null, nameof(Message)));
            emitter.Emit(new Scalar(null, Message));

            if (Hash != null)
            {
                emitter.Emit(new Scalar(null, nameof(Hash)));
                emitter.Emit(new Scalar(null, Hash));
            }

            if (Type != null)
            {
                emitter.Emit(new Scalar(null, nameof(Type)));
                emitter.Emit(new Scalar(null, Type));
            }

            if (StackTrace != null)
            {
                emitter.Emit(new Scalar(null, nameof(StackTrace)));
                emitter.Emit(new Scalar(null, StackTrace.Replace("\r\n", "\n")));
            }

            if (Facts is { Count: > 0 })
            {
                emitter.Emit(new Scalar(null, nameof(Facts)));
                nestedObjectSerializer(Facts);
            }

            if (Inner != null)
            {
                emitter.Emit(new Scalar(null, nameof(Inner)));
                nestedObjectSerializer(Inner);
            }

            if (Aggregated is { Length: > 0 })
            {
                emitter.Emit(new Scalar(null, nameof(Aggregated)));

                emitter.Emit(new SequenceStart(null, null, false, SequenceStyle.Any));

                foreach (var exceptionDto in Aggregated)
                {
                    nestedObjectSerializer(exceptionDto);
                }

                emitter.Emit(new SequenceEnd());
            }

            emitter.Emit(new MappingEnd());
        }
    }
}
