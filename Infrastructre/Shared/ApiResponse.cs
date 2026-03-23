
namespace Infrastructre.Shared
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public bool Error => !Success;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> SuccessResponse(T data) =>
            new ApiResponse<T> { Success = true, Data = data };

        public static ApiResponse<T> FailResponse(List<string> errors) =>
            new ApiResponse<T> { Success = false, Errors = errors };

        public static ApiResponse<T> FailResponse(string error) =>
            FailResponse(new List<string> { error });
    }
}
