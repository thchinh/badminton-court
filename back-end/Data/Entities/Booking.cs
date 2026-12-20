using BadmintonCourt.Data.Entities.Interfaces;
using BadmintonCourt.Data.Enums;
using System.Security.Cryptography;

namespace BadmintonCourt.Data.Entities;

public sealed class Booking : BaseEntity, ISoftDelete
{
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public DateTime? ExpiredAt { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public int CourtId { get; set; }
    public DateOnly BookingDate { get; set; }
    public DateOnly ScheduleDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int TotalHour { get; set; }
    public int? BookingParentId { get; set; }
    public Booking? BookingParent { get; set; }

    public ICollection<Booking> BookingChildrens { get; set; } = [];

    /// <summary>The user who created / owns the booking.</summary>
    public User User { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = [];
    /// <summary>Users linked to this booking via the UserBooking join table.</summary>
    public ICollection<UserBooking> UserBookings { get; set; } = [];
    public bool IsDelete { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }

    public static Booking Create(
        int userId, 
        int courtId, 
        int totalHour,
        decimal hourRate,
        TimeOnly startTime,
        TimeOnly endTime,
        DateOnly bookingDate)
        => new()
        {
            UserId = userId,
            BookingCode = GenerateBookingCode(),
            ExpiredAt = DateTime.UtcNow.AddHours(5), // If this booking is not complete, it will expire in 5 hour
            CourtId = courtId,
            ScheduleDate = bookingDate,
            BookingDate = DateOnly.FromDateTime(DateTime.Now),
            Status = BookingStatus.PendingPayment,
            TotalHour = totalHour,
            TotalAmount = hourRate,
            StartTime = startTime,
            EndTime =  endTime
        };

    public static string GenerateBookingCode()
        => "BK-" + GenerateSecureSixDigitCode();

    private static string GenerateSecureSixDigitCode()
        => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
