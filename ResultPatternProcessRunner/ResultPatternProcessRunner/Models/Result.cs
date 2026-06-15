
namespace ResultPatternProcessRunner.Models
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public ToolError? Error { get; }

        private Result(bool isSuccess, T? value, ToolError? error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value)
            => new Result<T>(true, value, null);

        public static Result<T> Failure(ToolError error)
            => new Result<T>(false, default, error);
    }
}
