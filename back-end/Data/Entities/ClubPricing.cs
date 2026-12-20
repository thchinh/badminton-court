using BadmintonCourt.Data.Entities.Interfaces;

namespace BadmintonCourt.Data.Entities;

public sealed class ClubPricing : BaseEntity
{
    public int ClubId { get; set; }
    /// <summary>0 = Sunday ... 6 = Saturday.</summary>
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal HourRate { get; set; }
    public decimal MemberRate { get; set; }

    public Club Club { get; set; } = null!;
}
