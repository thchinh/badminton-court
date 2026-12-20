using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Helpers;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Features.Courts;

public static class GetCourtById
{
    public sealed record Request(DateOnly Date, TimeOnly? Time) : IValidatorRequest;

    public sealed record Response(int Id, string Name, Dictionary<int, AvailableTimeDto> AvailableTimes);
    public sealed record AvailableTimeDto(bool CanBook, bool IsBooked, decimal HourRate);

    public sealed class Validate : AbstractValidator<Request>
    {
        public Validate()
        {
            RuleFor(x => x.Date)
                .Must(x => x >= DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("{PropertyName} must be greater than or equal today");

            RuleFor(x => x.Time)
                .Must(x => x >  TimeOnly.FromDateTime(DateTime.Now))
                .WithMessage("{PropertyName} must be greater than current Hour")
                .When(x =>  x.Time.HasValue && x.Date == DateOnly.FromDateTime(DateTime.Now));
        }
    }
    public sealed class Endpoint : IApiEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapGet("/api/courts/{id}", Handler).WithTags("Courts");
        }

        public async static Task<IResult> Handler(
            int id,
            [AsParameters] Request request,
            ApplicationDbContext context,
            CancellationToken cancellationToken
       )
        {
            if (id <= 0) return Results.Ok(BaseResponse.Invalid(id));

            var court = await context.Courts
                .Where(x => x.Status == Data.Enums.ActiveStatus.Active)
                .Select(x => new { x.Id, x.Name, x.ClubId })
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (court == null)
            {
                return Results.Ok(BaseResponse.NotFound(id));
            }

            var (filterDate, filterTime) = DateHelper.NormalizeDateTimefilter(request.Date, request.Time);

            // Checking booking date to get start and end time
            var bookedTimes = await context.Bookings
                .Where(x => x.CourtId == id && x.ScheduleDate == filterDate)
                .Select(x => new { x.StartTime, x.EndTime })
                .OrderBy(x => x.StartTime)
                .ToListAsync(cancellationToken);

            var clubPricings = await context.ClubPricings
                .Where(x => x.ClubId == court.ClubId && x.DayOfWeek == filterDate.DayOfWeek)
                .OrderBy(x => x.StartTime)
                .Select(x => new { x.StartTime, x.HourRate, x.EndTime })
                .ToListAsync(cancellationToken);

            // Pick available time zone
            var nonPeakHour = clubPricings[0];
            var peakHour = clubPricings[1];

            var availableTimes = new Dictionary<int, AvailableTimeDto>();
            
            for (var hour = nonPeakHour.StartTime.Hour; hour <= peakHour.EndTime.Hour; hour++)
            {
                var getHour = hour < peakHour.StartTime.Hour ? nonPeakHour : peakHour;
                var canBook = true;
                var isBooked = bookedTimes.Any(x => hour >= x.StartTime.Hour && hour < x.EndTime.Hour);
                
                var currentDateTime = DateTime.Now;
                if (filterDate == DateOnly.FromDateTime(currentDateTime))
                {
                    canBook = hour > TimeOnly.FromDateTime(currentDateTime).Hour;
                }

                availableTimes.TryAdd(hour, new AvailableTimeDto(canBook, isBooked, getHour.HourRate));
            }

            return Results.Ok(BaseResponse<Response>.Ok(new Response(court.Id, court.Name, availableTimes)));
        }
    }
}
