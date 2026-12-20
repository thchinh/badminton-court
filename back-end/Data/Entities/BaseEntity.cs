using BadmintonCourt.Data.Entities.Interfaces;

namespace BadmintonCourt.Data.Entities;

public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }
}
