using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Helpers;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using BadmintonCourt.Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Features.Clubs;

public static class GetClubById
{
    public sealed record Request(DateOnly? Date, TimeOnly? Time);
    public sealed record Response(
        int Id,
        string Name,
        string? ShortDescription,
        decimal Rating,
        string? LocationText,
        string? LocationLink,
        decimal? HourRate,
        IEnumerable<ClubImageDto> ClubImages,
        IEnumerable<VenueAmenityDto> VenueAmenities,
        IEnumerable<CourtDto> Courts
    );

    public sealed record VenueAmenityDto(string Name, string? Icon);
    public sealed record ClubImageDto(string ImageUrl, int Order);
    public sealed record CourtDto(int Id, string Name);

    public sealed class Endpoint : IApiEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapGet("/api/clubs/{id}", Handler).WithTags("Clubs");
        }

        public async static Task<IResult> Handler(
           [FromRoute] int id,
           [AsParameters] Request request,
           ApplicationDbContext context,
           CancellationToken cancellation)
        {
            var (filterDate, filterTime) = DateHelper.NormalizeDateTimefilter(request.Date, request.Time);
            var club = await context.Clubs
                .Where(c => c.Id == id && c.Status == ActiveStatus.Active)
                .Select(x => new Response
                    (
                      x.Id,
                      x.Name,
                      x.ShortDescription,
                      x.Rating,
                      x.LocationText,
                      x.LocationLink,
                      x.Pricings
                        .FirstOrDefault(cp => 
                                filterTime >= cp.StartTime &&
                                filterTime <= cp.EndTime &&
                                cp.DayOfWeek == filterDate.DayOfWeek).HourRate,
                      x.ClubImages.Select(i => new ClubImageDto(i.ImageUrl, i.Order)),
                      x.Amenities.Select(a => new VenueAmenityDto(a.Name, a.Icon)),
                      x.Courts
                        .Where(x => x.Status == ActiveStatus.Active)
                        .Select(c => new CourtDto(c.Id, c.Name))
                    )
                )
                .FirstOrDefaultAsync(cancellation);

            if (club == null)
            {
                return Results.BadRequest(BaseResponse.BadRequest($"Can't find club with id: {id}"));
            }

            return Results.Ok(BaseResponse<Response>.Ok(club));

        }
    }
}
