using ApiTemplate.Core.Entities.Auth;

namespace ApiTemplate.Core.Entities;

public class Entity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class SoftDeleteEntity : Entity
{
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted => DeletedAt.HasValue;
}

public interface IOwnedByUser
{
    Guid UserId { get; set; }
    User? User { get; set; }
}