using BadmintonCourt.Data.Entities.Interfaces;
using BadmintonCourt.Data.Enums;

namespace BadmintonCourt.Data.Entities;

public sealed class Court : BaseEntity, IAuditable, ISoftDelete
{
    public string Name { get; set; } = string.Empty;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public int ClubId { get; set; }

    public Club Club { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
    public bool IsDelete { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}