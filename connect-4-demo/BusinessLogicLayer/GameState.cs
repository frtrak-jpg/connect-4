namespace BusinessLogicLayer;

public class GameState
{
    public string GameStateId { get; set; } = "2";
    public DateTime CreatedAt { get; set; } // could be grabbed by file creation
    public GameConfig GameConfig { get; set; } // a one time thing
    public string GameType {get; set;} // a one time thing. Ai vs Ai, etc.
    private EPlayerType Player1Type {get; set;}
    private EPlayerType Player2Type {get; set;}
    public bool IsFinished { get; set; } // needs to see the winner
    public string Winner { get; set; }
    
    // how to do history of moves? undo? load game from 20 of 40 moves
    public List<Move>? Moves { get; set; } = [];
    
    public GameState(GameConfig gameConfig)
    {
        GameConfig = gameConfig;
        CreatedAt = DateTime.Now;
    }
    
   
}