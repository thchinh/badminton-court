
using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Helpers;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using BadmintonCourt.Data.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Features.Clubs;
public static class GetListClub
{
    public sealed record Request(
        DateOnly? Date,
        TimeOnly? Time,
        int? Duration,
        int[] TagIds,
        int? PageIndex,
        int? PageSize) : IValidatorRequest;

    public sealed record Response(
        int Id,
        string Name,
        string LocationText,
        string LocationLink,
        decimal Rating,
        decimal? AveragePrice);

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Date)
                .Must(x => x >= DateOnly.FromDateTime(DateTime.Now))
                .When(x => x.Date.HasValue)
                .WithMessage("{PropertyName} must be grater than or equal today");

            RuleFor(x => x.TagIds)
                .Must(x => x.Length <= 10)
                .WithMessage("{PropertyName} size can't be greater than 10")
                .Must(x => !x.Contains(0))
                .WithMessage("{PropertyName} must not contain zero")
                .When(x => x.TagIds is not null);
        }
    }

    public sealed class Endpoint : IApiEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapPost("api/clubs", Handler).WithTags("Clubs");
        }

        public async static Task<IResult> Handler(
            Request request,
            ApplicationDbContext context,
            CancellationToken cancellation)
        {
            var (filterDate, filterTime) = DateHelper.NormalizeDateTimefilter(request.Date, request.Time);

            var bookingTimeQuery = context.Bookings.Where(x => x.ScheduleDate == filterDate);

            if (request.Time is not null)
            {
                bookingTimeQuery = bookingTimeQuery.Where(x => request.Time == x.StartTime);
            }

            var courtBookedIds = await bookingTimeQuery
                .Select(x => x.CourtId)
                .ToListAsync(cancellation);

            var clubIds = await context.Courts
                .Where(x => !courtBookedIds.Contains(x.Id) && x.Status == ActiveStatus.Active)
                .GroupBy(x => x.ClubId)
                .Where(x => x.Count() > 0)
                .Select(x => x.Key)
                .ToListAsync(cancellation);

            // Filter on the entity first; project to Response last so EF can translate everything.
            var clubs = context.Clubs
                .Where(c => clubIds.Contains(c.Id) && c.Status == ActiveStatus.Active);

            if (request.TagIds is { Length: > 0 })
            {
                // EXISTS instead of JOIN: a club matching several tags is returned only once
                clubs = clubs.Where(c => c.ClubTags.Any(t => t.ClubId == c.Id && request.TagIds.Contains(t.TagId)));
            }

            var clubsQuery = from c in clubs
                             join cp in context.ClubPricings on c.Id equals cp.ClubId
                             where filterTime >= cp.StartTime &&
                               filterTime < cp.EndTime &&
                               cp.DayOfWeek == filterDate.DayOfWeek
                             select new Response(c.Id, c.Name, c.LocationText!, c.LocationLink!, c.Rating, cp.HourRate);

            var result = await PagedResponse<Response>.CreateAsync(clubsQuery, request.PageIndex, request.PageSize, cancellation);

            return Results.Ok(result);
        }
    }
}
