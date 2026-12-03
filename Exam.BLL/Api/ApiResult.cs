
namespace Exam.BLL.API
{
    public interface IApiResult<T>
    {
        bool IsSuccess { get; set; }
        string Message { get; set; }
        ApiResponseCode Code { get; set; }
        T? Data { get; set; }
    }
}
