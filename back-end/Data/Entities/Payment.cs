using BadmintonCourt.Data.Enums;

namespace BadmintonCourt.Data.Entities;

public sealed class Payment : BaseEntity
{
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? ProviderTxnId { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime? PaidAt { get; set; }

    public Booking Booking { get; set; } = null!;
}
