
namespace ResultPatternProcessRunner.Models
{
    public sealed class ProcessExecutionResult
    {
        public bool IsSuccess => Error is null;
        public string? Output { get; set; }

        public ToolError? Error { get; set; }
    }
}
