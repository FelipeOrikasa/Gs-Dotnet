namespace GsDotnet.API.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<LinkDto>? Links { get; set; }
    
    public static ApiResponse<T> SuccessResponse(T data, string message = "Success", List<LinkDto>? links = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Links = links
        };
    }
    
    public static ApiResponse<T> ErrorResponse(string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message
        };
    }
}

