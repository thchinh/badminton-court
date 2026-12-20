namespace BadmintonCourt.Data.Entities.Interfaces;

public interface ISoftDelete
{
    bool IsDelete { get; set; }
    DateTime? DeletedAt { get; set; }
    int? DeletedBy { get; set; }
}