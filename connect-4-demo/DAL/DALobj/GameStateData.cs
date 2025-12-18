using BusinessLogicLayer;

namespace DAL;

public class GameStateData : BaseEntity
{
    public string? GameName { get; set; }
    public DateTime CreatedAt { get; set; }
    public GameConfig GameConfig { get; set; } = default!;
    public Guid GameConfigId { get; set; }
    public string GameType { get; set; } = default!;
    public string Player1Name { get; set; }  = default!;
    public string Player2Name { get; set; } = default!;
    public ECellState LastMoveBy { get; set; }
    public bool IsFinished { get; set; } // needs to see the winner
    public string? Winner { get; set; }
    public string BoardSnapShotsJson { get; set; } = default!;

}