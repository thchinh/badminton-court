using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Helpers;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Features.Courts;

public static class GetListCourt
{
    public sealed record Request(
       int ClubId,
       int? PageIndex,
       int? PageSize
    );

    public sealed record Response(int Id, string Name);

    public sealed class Endpoint : IApiEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapGet("/api/courts", Handler).WithTags("Courts");
        }
        public async static Task<IResult> Handler(
           [AsParameters] Request request,
           ApplicationDbContext context,
           CancellationToken cancellation)
        {
            var isExistedClub = await context.Clubs
                .Where(x => x.Status == Data.Enums.ActiveStatus.Active)
                .AnyAsync(x => x.Id == request.ClubId, cancellation);

            if (!isExistedClub)
                return Results.Ok(BaseResponse.BadRequest($"Can not find club with Id: {request.ClubId}"));

            var query = context.Courts.Where(x => x.ClubId == request.ClubId);

            var result = await PagedResponse<Response>
                .CreateAsync(query.Select(x => new Response(x.Id, x.Name)), request.PageIndex, request.PageSize, cancellation);

            return Results.Ok(BaseResponse<PagedResponse<Response>>.Ok(result));
        }
    }
}
