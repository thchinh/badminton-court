using BadmintonCourt.Constants;
using BadmintonCourt.Contracts.Dtos;
using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Data;
using BadmintonCourt.Data.Entities;
using BadmintonCourt.Data.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Features.Bookings;

public static class CreateBooking
{
    public sealed record Request(int CourtId, int[] Times, DateOnly BookingDate) : IValidatorRequest;
    public sealed record Response();

    public class Validation : AbstractValidator<Request>
    {
        public Validation()
        {
            RuleFor(x => x.Times)
                .Must(x => x.Length > 0)
                .WithMessage("Item of {PropertyName} can not be empty")
                .Must(x => x.All(x => x > 0))
                .WithMessage("Item of {PropertyName} must be greater than 0")
                .Must(x => x.Length < 24)
                .WithMessage("Length of time must be within 24 hour");

            RuleFor(x => x.CourtId)
                .Must(x => x > 0)
                .WithMessage("{PropertyName} must grater than 0");

            RuleFor(x => x.BookingDate)
                .Must(x => x >= DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("{PropertyName} must grater than or equal today");

            // Booking for today: every hour must not have started yet
            // (same rule as GetCourtById: canBook = hour > current hour)
            RuleForEach(x => x.Times)
                .Must(hour => hour > DateTime.Now.Hour)
                .WithMessage((_, hour) => $"Hour {hour} has already passed today")
                .When(x => x.Times is not null && x.BookingDate == DateOnly.FromDateTime(DateTime.Now));
        }
    }

    public sealed class Endpoint : IApiEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(WebApplication application)
        {
            return application.MapPost("/api/bookings", Handler).WithTags("Bookings");
        }

        public async static Task<IResult> Handler(
            Request request,
            ApplicationDbContext context,
            CancellationToken cancellation
       )
        {
            var court = await context.Courts
                .FirstOrDefaultAsync(x => 
                    x.Id == request.CourtId && 
                    x.Status == ActiveStatus.Active &&
                    x.Club.Status == ActiveStatus.Active,
                cancellation);

            if (court is null)
                return Results.Ok(BaseResponse.BadRequest($"Can not figure out Court with Id: {request.CourtId}"));

            var hourRanges = await context.ClubPricings
                .OrderBy(x => x.StartTime)
                .Where(x => x.DayOfWeek == request.BookingDate.DayOfWeek && x.ClubId == court.ClubId)
                .ToListAsync(cancellation);

            if (hourRanges.Count == 0)
                return Results.Ok(BaseResponse.Fail("Unprocessable content since Hour range didn't setup", System.Net.HttpStatusCode.UnprocessableContent));

            // Creat booking in base on time input
            var normalPricing = hourRanges.First();
            var peakPricing = hourRanges.Count == 1 ? normalPricing : hourRanges.Last();
            var minHour = normalPricing.StartTime.Hour;
            var maxHour = peakPricing.EndTime.Hour;

            var isInvalidTime = request.Times.Order().Any(x => x < minHour || x >= maxHour);

            if (isInvalidTime)
                return Results.Ok(BaseResponse.BadRequest($"Please input the hour in range from {minHour}:00 to {maxHour}:00"));

            var booking = CreateBookingCourt(request, normalPricing, peakPricing, court.Id);

            // Check over with current booking in system and throw exception if conflict booking
            var checkingList = new List<Booking> { booking }.Concat(booking.BookingChildrens ?? []);
            var now = DateTime.UtcNow;
            var existing = await context.Bookings
                    .Where(x =>
                        x.CourtId == court.Id &&
                        x.ScheduleDate == request.BookingDate &&
                        x.Status != BookingStatus.Cancelled &&
                        !(x.Status == BookingStatus.PendingPayment && x.ExpiredAt < now))
                    .Select(x => new { x.StartTime, x.EndTime })
                    .ToListAsync(cancellation);

            var conflictBookings = checkingList
                .Where(c => existing.Any(e => e.StartTime < c.EndTime && c.StartTime < e.EndTime))
                .ToList();
            
            if (conflictBookings.Count != 0)
            {
                var msgError = $"You already booked some hours: {string.Join(", ", conflictBookings.Select(x => $"{x.StartTime} - {x.EndTime}"))}";
                return Results.Ok(BaseResponse.BadRequest(msgError));
            }

            await context.AddAsync(booking, cancellation);
            await context.SaveChangesAsync(cancellation);

            return Results.Ok(BaseResponse.Ok("Booking was created successfully!"));
        }

        private static Booking CreateBookingCourt(
            Request request, 
            ClubPricing normalPricing, 
            ClubPricing peakPricing,
            int courtId
        )
        {
            // 3 items: 5, 8, 9, 10, 13, 15
            var hours = request.Times.Order().Distinct().ToArray();
            var groups = new List<List<int>>();
            foreach (var h in hours)
            {
                if (groups.Count > 0 && groups[^1][^1] + 1 == h) 
                    groups[^1].Add(h);
                else 
                    groups.Add([h]);
            }

            Booking? root = null;
            foreach (var g in groups)
            {
                var booking = Booking.Create(
                    Shared.UserId, 
                    courtId,
                    totalHour: g.Count,
                    hourRate: g.Sum(h => GetHourRate(normalPricing, peakPricing, h)),
                    startTime: new TimeOnly(g[0], 0),
                    endTime: new TimeOnly(g[^1] + 1, 0),
                    request.BookingDate);           // handle 24 separately

                if (root is null) root = booking;
                else root.BookingChildrens.Add(booking);
            }

            return root!;
        }

        private static decimal GetHourRate(ClubPricing min, ClubPricing max, int hour)
        {
            return hour < min.EndTime.Hour ? min.HourRate : max.HourRate;
        }
    }
}
