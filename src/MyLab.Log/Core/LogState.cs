namespace MyLab.Log.Core;

public record LogState
(
    string Message,
    LogStateProperties? Properties = null
);