namespace LearningEnglishAPI.Models
{
    public class ApiResponse<T>
    {
        public int ResponseCode { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse(int code, string message, T? data = default)
        {
            ResponseCode = code;
            Message = message;
            Data = data;
        }
    }
}
