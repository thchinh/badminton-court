using BadmintonCourt.Data.Enums;

namespace BadmintonCourt.Data.Entities;

public sealed class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public AuthProvider Provider { get; set; }

    /// <summary>Bookings this user created (Booking.UserId).</summary>
    public ICollection<Booking> Bookings { get; set; } = [];
    /// <summary>Bookings linked via the UserBooking join table.</summary>
    public ICollection<UserBooking> UserBookings { get; set; } = [];
}
