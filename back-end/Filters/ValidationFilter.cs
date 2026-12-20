using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Interfaces;
using FluentValidation;
using System.Net;

namespace BadmintonCourt.Filters;

public sealed class ValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var services = context.HttpContext.RequestServices;
        var validatorArguments = context.Arguments.OfType<IValidatorRequest>();

        foreach (var argument in validatorArguments)
        {
            if (argument is null) continue;

            // Find a validator for this argument's type, if one is registered
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (services.GetService(validatorType) is not IValidator validator) continue;

            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument),
                context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                return Results.Json(
                    BaseResponse.BadRequest("Validation failed.", [.. result.Errors.Select(e => e.ErrorMessage)]), 
                    statusCode: (int)HttpStatusCode.BadRequest
                );
            }
        }

        return await next(context);
    }
}