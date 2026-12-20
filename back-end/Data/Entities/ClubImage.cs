namespace BadmintonCourt.Data.Entities;

public sealed class ClubImage : BaseEntity
{
    public required string ImageUrl { get; set; }
    public int Order { get; set; }
    public bool IsMain { get; set; }
    public int ClubId { get; set; }
    public Club? Club { get; set; }
}
