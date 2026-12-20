namespace BadmintonCourt.Data.Entities;

public sealed class VenueAmenity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public int ClubId { get; set; }

    public Club Club { get; set; } = null!;
}

