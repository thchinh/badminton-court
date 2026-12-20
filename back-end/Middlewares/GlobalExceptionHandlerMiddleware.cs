using BadmintonCourt.Contracts.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BadmintonCourt.Middlewares;

public class GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DbUpdateException ex)
        {
            //logger.LogWarning(ex, "Unique constraint violation");
            await WriteAsync(context, BaseResponse.Conflict(ex.Message), HttpStatusCode.Conflict);
        }
        catch (BadHttpRequestException ex) when (ex.InnerException is System.Text.Json.JsonException jsonEx)
        {
            //logger.LogWarning(ex, "Invalid JSON body");
            // jsonEx.Path looks like "$.startTime"
            var field = jsonEx.Path?.TrimStart('$', '.') ?? "body";
            await WriteAsync(context, BaseResponse.BadRequest($"Field '{field}' has an invalid format."), HttpStatusCode.BadRequest);
        }
        catch (BadHttpRequestException ex)
        {
            //logger.LogWarning(ex, "Bad request");
            await WriteAsync(context, BaseResponse.BadRequest(ex.Message), HttpStatusCode.BadRequest);
        }
        catch (Exception ex)
        {
            // The exception text is logged only. Clients get the code.
            //logger.LogError(ex, "Unhandled exception occurred");
            await WriteAsync(context, BaseResponse.BadRequest(ex.Message), HttpStatusCode.BadRequest);
        }
    }

    private static async Task WriteAsync(HttpContext context, BaseResponse baseResponse, HttpStatusCode httpStatusCode)
    {
        // Make sure to set the status code before writing to the response body
        context.Response.StatusCode = (int)httpStatusCode;
        await context.Response.WriteAsJsonAsync(baseResponse);
    }
}
