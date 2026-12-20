
using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using FluentValidation;

namespace BadmintonCourt.Features.Tags;
public static class GetListTag
{
    public record Request(string? Search, int? PageIndex, int? PageSize);

    public record Response(int Id, string Name, string Slug);

    public sealed class Endpoint : IApiEndpoint {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapGet("api/tags", Handler).WithTags("Tags");
        }

        private async static Task<IResult> Handler(
            [AsParameters] Request request, 
            ApplicationDbContext context, 
            CancellationToken cancellation)
        {
            var query = context.Tags.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x => request.Search.Contains(x.Name));
            }

            var selectedQuery = query.Select(x => new Response(x.Id, x.Name, x.Slug));

            var result = await PagedResponse<Response>.CreateAsync(selectedQuery, request.PageIndex, request.PageSize, cancellation);

            return Results.Ok(result);
        }
    }
}
