namespace BadmintonCourt.Data.Entities;

/// <summary>Filterable label for clubs, e.g. Indoor, Outdoor, Wood floor, Downtown.</summary>
public sealed class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public ICollection<ClubTag> ClubTags { get; set; } = [];
}
