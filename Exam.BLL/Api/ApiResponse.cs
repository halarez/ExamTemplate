
namespace Exam.BLL.API
{
    public class ApiResponse<T> : IApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ApiResponseCode Code { get; set; }
        public T? Data { get; set; }

        public ApiResponse(
            bool isSuccess,
            string message,
            ApiResponseCode code,
            T? data = default)
        {
            IsSuccess = isSuccess;
            Message = message;
            Code = code;
            Data = data;
        }
    }
}
