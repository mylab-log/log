using MyLab.Log.ExceptionModel;

namespace MyLab.Log.Core;

public record LogState
(
    string Message,
    LogFacts? Facts = null,
    ExceptionDto? Exception = null
);