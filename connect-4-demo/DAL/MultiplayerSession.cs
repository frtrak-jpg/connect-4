using System.ComponentModel.DataAnnotations;

namespace DAL;

public class MultiplayerSession : BaseEntity
{
    [MaxLength(64)]
    public string JoinToken { get; set; } = Guid.NewGuid().ToString("N");
    public Guid GameStateId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}