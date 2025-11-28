namespace BusinessLogicLayer;

public class GameState : BaseEntity
{
    public DateTime CreatedAt { get; set; } // could be grabbed by file creation
    public GameConfig GameConfig { get; set; } // a one time thing
    public string GameType { get; set; } = default!;// a one time thing. Ai vs Ai, etc.
    private EPlayerType Player1Type {get; set;}
    private EPlayerType Player2Type {get; set;}
    public ECellState MoveBy { get; set; } = default!;
    public bool IsFinished { get; set; } // needs to see the winner
    public string? Winner { get; set; }
    
    // how to do history of moves? undo? load game from 20 of 40 moves
    //public List<Move>? Moves { get; set; } = [];
    
    public List<ECellState[][]> BoardSnapshots { get; set; } = [];
    
    public GameState(GameConfig gameConfig, ECellState[,] boardSnapshot)
    {
        GameConfig = gameConfig;
        CreatedAt = DateTime.Now;
        BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(boardSnapshot));
    }
    
   
}