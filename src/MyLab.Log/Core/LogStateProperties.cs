using MyLab.Log.ExceptionModel;

namespace MyLab.Log.Core;

public record LogStateProperties
(
    LogFacts? Facts = null, 
    ExceptionDto? Exception = null
);