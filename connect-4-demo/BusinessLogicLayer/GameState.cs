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
    
    public void AddSnapshot(ECellState[,] board)
    {
        BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(board));
    }

    public ECellState[,] GetLastBoard()
    {
        if (BoardSnapshots.Count == 0)
            throw new InvalidOperationException("No board snapshots available.");

        var last = BoardSnapshots[^1];
        return JsonArrayHelper.ToGameboard(last);
    }
    
    public bool TryUndo(out ECellState[,] boardAfterUndo)
    {
        if (BoardSnapshots.Count <= 1)
        {
            boardAfterUndo = GetLastBoard();
            return false;
        }

        BoardSnapshots.RemoveAt(BoardSnapshots.Count - 1);
        boardAfterUndo = GetLastBoard();
        return true;
    }

    public override string ToString()
    {
        return $"{CreatedAt:yyyy-MM-dd-HH-mm-ss} - {GameConfig}";
    }
}