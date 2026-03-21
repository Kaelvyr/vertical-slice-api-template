namespace ApiTemplate.Core.Entities.Auth;

public class Session : IOwnedByUser
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public required string RefreshToken { get; set; }
    public required Guid UserId { get; set; }
    public required DateTime EspiresAt { get; set; }

    public virtual User? User { get; set; }
}
