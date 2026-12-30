namespace SmaratHR.Application.Common.Models;

public class Response<T>
{
    public bool Success { get; set; }

    public string Message { get; set; }

    public T? Data { get; set; }

    public List<string>? Errors { get; set; }

    public Response()
    {

    }

    public static Response<T> SuccessResponse(
        T data,
        string message = "Operation completed successfully")
    {
        return new Response<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }


    public static Response<T> FailureResponse(
        string message,
        List<string>? errors = null)
    {
        return new Response<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}