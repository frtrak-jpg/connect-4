using BusinessLogicLayer;

namespace DAL;

public class GameStateData : BaseEntity
{
    public DateTime CreatedAt { get; set; } // could be grabbed by file creation
    public GameConfig GameConfig { get; set; } = default!; // a one time thing
    public string GameType { get; set; } = default!;// a one time thing. Ai vs Ai, etc.
    public ECellState MoveBy { get; set; } = default!;
    public bool IsFinished { get; set; } // needs to see the winner
    public string? Winner { get; set; }
    
    // how to do history of moves? undo? load game from 20 of 40 moves
    //public List<Move>? Moves { get; set; } = [];

    public string BoardSnapShotsJson { get; set; } = default!;

}