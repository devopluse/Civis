namespace Civis.Application.Common
{
        public sealed class Result
        {
            public bool IsSuccess { get; }
            public string? Error { get; }

            private Result(bool ok, string? errorMessage)
            {
                IsSuccess = ok;
                Error = errorMessage;
            }

            public static Result Success() => new(true, null);
            public static Result Failure(string errorMessage) => new(false, errorMessage);
        }

        public sealed class Result<T>
        {
            public bool IsSuccess { get; }
            public string? Error { get; }
            public T? Value { get; }

            private Result(bool ok, T? value, string? errorMessage)
            {
                IsSuccess = ok;
                Value = value;
                Error = errorMessage;
            }

            public static Result<T> Success(T value) => new(true, value, null);
            public static Result<T> Failure(string errorMessage) => new(false, default, errorMessage);
        }
}
