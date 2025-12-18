namespace DAL;

public class MultiplayerSession : BaseEntity
{
    public string JoinToken { get; set; } = Guid.NewGuid().ToString("N");
    public Guid GameStateId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}