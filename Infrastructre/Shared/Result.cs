
namespace Infrastructre.Shared
{
    public class Result<T>
    {
        public bool Succeeded { get; set; }
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = [];
        public int StatusCode { get; set; }

        public static Result<T> Success(T data, int statusCode = 200) =>
            new Result<T> { Succeeded = true, Data = data, StatusCode = statusCode };

        public static Result<T> Fail(List<string> errors, int statusCode = 400) =>
            new Result<T> { Succeeded = false, Errors = errors, StatusCode = statusCode };

        public static Result<T> Fail(string error, int statusCode = 400) =>
            Fail(new List<string> { error }, statusCode);
    }
}
