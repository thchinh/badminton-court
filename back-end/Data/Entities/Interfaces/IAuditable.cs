namespace BadmintonCourt.Data.Entities.Interfaces;

public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    int? CreatedBy { get; set; }
    DateTime ModifiedAt { get; set; }
    string? ModifiedBy { get; set; }
}