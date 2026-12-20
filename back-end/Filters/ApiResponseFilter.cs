
using BadmintonCourt.Contracts.Dtos;

namespace BadmintonCourt.Filters;

public sealed class ApiResponseFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var result = await next(context);

        // If the endpoint already returned an IResult (e.g., TypedResults.NotFound), leave it as is
        // or inspect IValueHttpResult to wrap its inner value.
        if (result is IValueHttpResult valueResult)
        {
            var res = valueResult.Value! as BaseResponse;
            var statusCode = res!.StatusCode;

            return Results.Json(valueResult.Value, statusCode: statusCode);
        }

        // If the handler returned a raw POCO directly (e.g., return product;)
        if (result is not IResult)
        {
            return Results.Ok(BaseResponse<object>.Ok(result!));
        }

        return result;
    }
}
