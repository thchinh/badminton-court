using System.Net;

namespace BadmintonCourt.Contracts.Dtos;

public class BaseResponse
{
    public const string InvalidMessage = "Invalid Item with Id:";
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string>? Errors { get; set; }

    public static BaseResponse Ok(string message = "Success") 
        => new() { IsSuccess = true, Message = message, StatusCode = (int)HttpStatusCode.OK };

    public static BaseResponse Fail(string message, HttpStatusCode statusCode, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors, StatusCode = (int)statusCode };

    public static BaseResponse BadRequest(string message = "Bad request", List<string>? errors = null) 
        => new() { IsSuccess = false, Message = message, Errors = errors, StatusCode = (int)HttpStatusCode.BadRequest };

    public static BaseResponse Conflict(string message = "Conflict", List<string>? errors = null)
       => new() { IsSuccess = false, Message = message, Errors = errors, StatusCode = (int)HttpStatusCode.Conflict };
    public static BaseResponse NotFound(int id) 
        => new() { IsSuccess = false, Message = $"Can not find Item with Id: {id}", StatusCode = (int)HttpStatusCode.BadRequest };

    public static BaseResponse Invalid(int id)
    => new() { IsSuccess = false, Message = $"{InvalidMessage} {id}", StatusCode = (int)HttpStatusCode.BadRequest };
}

public class BaseResponse<T> : BaseResponse
{
    public T? Data { get; set; }

    public static BaseResponse<T> Ok(T? data, string message = "Success") 
        => new() { Data = data, Message = message, IsSuccess = true, StatusCode = (int)HttpStatusCode.OK };
}
