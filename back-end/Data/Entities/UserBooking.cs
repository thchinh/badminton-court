using BadmintonCourt.Data.Entities.Interfaces;

namespace BadmintonCourt.Data.Entities;

/// <summary>Join table User &lt;-&gt; Booking. Composite key (UserId, BookingId).</summary>
public sealed class UserBooking : IEntity
{
    public int UserId { get; set; }
    public int BookingId { get; set; }

    public User User { get; set; } = null!;
    public Booking Booking { get; set; } = null!;
}
