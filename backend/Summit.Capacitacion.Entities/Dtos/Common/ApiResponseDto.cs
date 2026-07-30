namespace Summit.Capacitacion.Entities.Dtos.Common;

public class ApiResponseDto<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }

    // Helpers opcionales 
    public static ApiResponseDto<T> SuccessResult(T data, string message = "OK")
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponseDto<T> ErrorResult(string message)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Message = message,
            Data = default
        };
    }
}