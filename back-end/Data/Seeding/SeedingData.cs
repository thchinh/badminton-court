using BadmintonCourt.Data.Entities;
using BadmintonCourt.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Data.Seeding;

/// <summary>
/// Inserts sample data in foreign-key order (parents before children):
///  1. Tags            5. ClubPricings    9. BookingItems
///  2. Clubs           6. Courts         10. UserBookings
///  3. ClubTags        7. Users          11. Payments
///  4. VenueAmenities  8. Bookings
/// Runs once: skipped when the database already has a club.
/// </summary>
public static class SeedingData
{
    public static async Task SeedingDataAsync(this WebApplication application, CancellationToken ct = default)
    {
        // Insert sample data once (skipped if the database already has clubs).
        using var scope = application.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (await db.Clubs.IgnoreQueryFilters().AnyAsync(ct))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // 1. Tags (filterable in the UI)
        var indoor = new Tag { Name = "Indoor", Slug = "indoor" };
        var outdoor = new Tag { Name = "Outdoor", Slug = "outdoor" };
        var wood = new Tag { Name = "Wood floor", Slug = "wood-floor" };
        var synthetic = new Tag { Name = "Synthetic mat", Slug = "synthetic-mat" };
        var downtown = new Tag { Name = "Downtown", Slug = "downtown" };
        db.Tags.AddRange(indoor, outdoor, wood, synthetic, downtown);
        await db.SaveChangesAsync(ct);

        // 2. Clubs
        var sunrise = NewClub("Sunrise Badminton Club", "sunrise-badminton-club",
            "Air-conditioned indoor courts with professional mats.", 4.8m,
            "12 Nguyen Van Linh, District 7, Ho Chi Minh City", "https://maps.google.com/?q=Sunrise+Badminton+Club", now);
        var greenField = NewClub("Green Field Sports Center", "green-field-sports-center",
            "Indoor and outdoor courts in one place.", 4.5m,
            "45 Le Van Viet, Thu Duc City, Ho Chi Minh City", "https://maps.google.com/?q=Green+Field+Sports+Center", now);
        var riverside = NewClub("Riverside Racket Club", "riverside-racket-club",
            "Open-air courts with a riverside view in the city centre.", 4.2m,
            "88 Tran Hung Dao, District 1, Ho Chi Minh City", "https://maps.google.com/?q=Riverside+Racket+Club", now);
        db.Clubs.AddRange(sunrise, greenField, riverside);
        await db.SaveChangesAsync(ct);

        // 3. ClubTags
        AddClubTags(db, sunrise.Id, indoor, wood);
        AddClubTags(db, greenField.Id, indoor, outdoor, synthetic);
        AddClubTags(db, riverside.Id, outdoor, synthetic, downtown);
        await db.SaveChangesAsync(ct);

        // 4. VenueAmenities
        foreach (var club in new[] { sunrise, greenField, riverside })
        {
            db.VenueAmenities.AddRange(
                new VenueAmenity { ClubId = club.Id, Name = "Parking", Icon = "parking" },
                new VenueAmenity { ClubId = club.Id, Name = "Shower", Icon = "shower" },
                new VenueAmenity { ClubId = club.Id, Name = "Wi-Fi", Icon = "wifi" });
        }
        db.VenueAmenities.AddRange(
            new VenueAmenity { ClubId = sunrise.Id, Name = "Air conditioning", Icon = "air-conditioner" },
            new VenueAmenity { ClubId = sunrise.Id, Name = "Racket rental", Icon = "racket" },
            new VenueAmenity { ClubId = greenField.Id, Name = "Canteen", Icon = "food" });
        await db.SaveChangesAsync(ct);

        // 5. ClubPricings: every day, off-peak 05:00-16:00 and peak 16:00-22:00, weekend +20%.
        AddPricings(db, sunrise.Id, offPeak: 80_000m, peak: 120_000m);
        AddPricings(db, greenField.Id, offPeak: 60_000m, peak: 100_000m);
        AddPricings(db, riverside.Id, offPeak: 70_000m, peak: 110_000m);
        await db.SaveChangesAsync(ct);

        // 6. Courts
        var sunriseCourts = NewCourts(sunrise.Id, 4, now);
        var greenFieldCourts = NewCourts(greenField.Id, 3, now);
        var riversideCourts = NewCourts(riverside.Id, 2, now);
        riversideCourts[1].Status = ActiveStatus.Maintenance;
        db.Courts.AddRange(sunriseCourts.Concat(greenFieldCourts).Concat(riversideCourts));
        await db.SaveChangesAsync(ct);

        // 7. Users
        var an = new User { FullName = "Nguyen Van An", Phone = "0901000001", Email = "an.nguyen@example.com", Provider = AuthProvider.Google };
        var binh = new User { FullName = "Tran Thi Binh", Phone = "0901000002", Email = "binh.tran@example.com", Provider = AuthProvider.Google };
        var cuong = new User { FullName = "Le Minh Cuong", Phone = "0901000003", Email = "cuong.le@example.com", Provider = AuthProvider.Google };
        db.Users.AddRange(an, binh, cuong);
        await db.SaveChangesAsync(ct);

        // 8. Bookings
        var confirmed = new Booking
        {
            UserId = an.Id,
            BookingCode = "BK-000001",
            TotalAmount = 2 * 120_000m,
            Status = BookingStatus.Confirmed,
            CourtId = sunriseCourts[0].Id,
            BookingDate = today.AddDays(1),
            StartTime = new TimeOnly(18, 0),
            EndTime = new TimeOnly(18, 0).AddHours(2)
        };
        var pending = new Booking
        {
            UserId = binh.Id,
            BookingCode = "BK-000002",
            TotalAmount = 1 * 100_000m,
            ExpiredAt = now.AddMinutes(15),
            Status = BookingStatus.PendingPayment,
            BookingDate = today.AddDays(2),
            StartTime = new TimeOnly(19, 0),
            EndTime = new TimeOnly(19, 0).AddHours(1),
            CourtId = greenFieldCourts[0].Id
        };
        var completed = new Booking
        {
            UserId = cuong.Id,
            BookingCode = "BK-000003",
            TotalAmount = 2 * 70_000m,
            Status = BookingStatus.Completed,
            BookingDate = today.AddDays(-3),
            StartTime = new TimeOnly(7, 0),
            EndTime = new TimeOnly(7, 0).AddHours(2),
            CourtId = riversideCourts[0].Id
        };
        db.Bookings.AddRange(confirmed, pending, completed);
        await db.SaveChangesAsync(ct);

        // 10. UserBookings (players sharing a booking)
        db.UserBookings.AddRange(
            new UserBooking { UserId = an.Id, BookingId = confirmed.Id },
            new UserBooking { UserId = binh.Id, BookingId = confirmed.Id },
            new UserBooking { UserId = binh.Id, BookingId = pending.Id },
            new UserBooking { UserId = cuong.Id, BookingId = completed.Id });
        await db.SaveChangesAsync(ct);

        // 11. Payments
        db.Payments.AddRange(
            new Payment
            {
                BookingId = confirmed.Id,
                Amount = confirmed.TotalAmount,
                Method = PaymentMethod.BankTransfer,
                ProviderTxnId = "MOMO-TXN-000001",
                Status = PaymentStatus.Paid,
                PaidAt = now.AddMinutes(-30)
            },
            new Payment
            {
                BookingId = pending.Id,
                Amount = pending.TotalAmount,
                Method = PaymentMethod.BankTransfer,
                Status = PaymentStatus.Pending
            },
            new Payment
            {
                BookingId = completed.Id,
                Amount = completed.TotalAmount,
                Method = PaymentMethod.BankTransfer,
                Status = PaymentStatus.Paid,
                PaidAt = now.AddDays(-3)
            });
        await db.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
    }

    private static void AddClubTags(ApplicationDbContext db, int clubId, params Tag[] tags) =>
        db.ClubTags.AddRange(tags.Select(tag => new ClubTag { ClubId = clubId, TagId = tag.Id }));

    private static Club NewClub(string name, string slug, string description, decimal rating,
        string locationText, string locationLink, DateTime now) => new()
    {
        Name = name,
        Slug = slug,
        ShortDescription = description,
        Rating = rating,
        LocationText = locationText,
        LocationLink = locationLink,
        Status = ActiveStatus.Active,
        CreatedAt = now,
        ModifiedAt = now
    };

    private static List<Court> NewCourts(int clubId, int count, DateTime now) =>
        [.. Enumerable.Range(1, count)
            .Select(i => new Court
            {
                ClubId = clubId,
                Name = $"Court {i}",
                Status = ActiveStatus.Active,
                CreatedAt = now,
                ModifiedAt = now
            })];

    private static void AddPricings(ApplicationDbContext db, int clubId, decimal offPeak, decimal peak)
    {
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var weekend = day is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var factor = weekend ? 1.2m : 1m;

            db.ClubPricings.AddRange(
                new ClubPricing
                {
                    ClubId = clubId,
                    DayOfWeek = day,
                    StartTime = new TimeOnly(5, 0),
                    EndTime = new TimeOnly(16, 0),
                    HourRate = offPeak * factor,
                    MemberRate = offPeak * factor * 0.9m
                },
                new ClubPricing
                {
                    ClubId = clubId,
                    DayOfWeek = day,
                    StartTime = new TimeOnly(16, 0),
                    EndTime = new TimeOnly(22, 0),
                    HourRate = peak * factor,
                    MemberRate = peak * factor * 0.9m
                });
        }
    }
}
