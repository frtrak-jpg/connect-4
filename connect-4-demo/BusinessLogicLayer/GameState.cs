namespace BusinessLogicLayer;

public class GameState
{
    public string? GameName { get; set; }
    public DateTime CreatedAt { get; set; }
    public GameConfig GameConfig { get; set; }
    public string GameType { get; set; } = "Human vs Human";// a one time thing. Ai vs Ai, etc.
    public ECellState LastMoveBy { get; set; }

    public string Player1Name { get; set; } = "Player 1";
    public string Player2Name { get; set; } = "Player 2";
    public bool IsFinished { get; set; }
    public string? Winner { get; set; }
    public List<ECellState[][]> BoardSnapshots { get; set; } = [];
    
    //public List<ECellState[,]> BoardSnapshots { get; set; } = [];
    
    public GameState(GameConfig gameConfig, ECellState[,]? boardSnapshot = null, string player1Name = "Player 1", string player2Name = "Player 2")
    {
        if (boardSnapshot == null)
        {
            JsonArrayHelper.GetEmptyBoard(gameConfig);
        }
        GameConfig = gameConfig;
        CreatedAt = DateTime.Now;
        Player1Name = player1Name;
        Player2Name = player2Name;
        if (boardSnapshot != null)
        {
            BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(boardSnapshot));
        }
        else
        {
            var emptyBoard = JsonArrayHelper.GetEmptyBoard(gameConfig);
            BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(emptyBoard));
        }
        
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