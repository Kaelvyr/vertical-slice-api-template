namespace ApiTemplate.Core.Entities;

public class Session
{
    public Guid Id { get; } = Guid.CreateVersion7();
    public string RefreshToken { get; set; }
    public Guid UserId { get; set; }
    public DateTime EspiresAt { get; set; }

    public virtual User User { get; set; }
}
