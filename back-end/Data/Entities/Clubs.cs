using BadmintonCourt.Data.Entities.Interfaces;
using BadmintonCourt.Data.Enums;

namespace BadmintonCourt.Data.Entities;

public sealed class Club : BaseEntity, IAuditable, ISoftDelete
{
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public decimal Rating { get; set; }
    public string? LocationText { get; set; }
    public string? LocationLink { get; set; }
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public string Slug { get; set; } = string.Empty;

    public ICollection<ClubTag> ClubTags { get; set; } = [];
    public ICollection<ClubPricing> Pricings { get; set; } = [];
    public ICollection<VenueAmenity> Amenities { get; set; } = [];
    public ICollection<Court> Courts { get; set; } = [];
    public ICollection<ClubImage> ClubImages { get; set; } = [];
    public bool IsDelete { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}