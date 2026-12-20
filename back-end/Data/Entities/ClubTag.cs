using BadmintonCourt.Data.Entities.Interfaces;

namespace BadmintonCourt.Data.Entities;

/// <summary>Join table Club &lt;-&gt; Tag. Composite key (ClubId, TagId).</summary>
public sealed class ClubTag : IEntity
{
    public int ClubId { get; set; }
    public int TagId { get; set; }

    public Club Club { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
