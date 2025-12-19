
namespace BusinessLogicLayer;

public class GameBrain
{
    private ECellState [,] GameBoard { get; set; } // 0 is x; 1 is y
    private GameConfig GameConfig { get; set; }
    private string Player1Name { get; set; }
    private string Player2Name { get; set; }
    private bool NextMoveByRed { get; set; } = true;
    public GameState CurrentState { get; set; }
    private AiPlayer? AiPlayer { get; set; }
    public GameBrain(GameConfig configuration, string player1Name, string player2Name, 
        GameState? currentState = null)
    {
        // x will be with, y will be height
        // need to decide where is the gameboards direction on the x y axis
        // i think we will go in all positives x pos; y pos
        // 0:0 bottom left
        GameConfig = configuration;  // need to save the config to access the players etc like whos human, whos ai
        Player1Name = player1Name;
        Player2Name = player2Name;
        
        if (currentState != null)
        {
            CurrentState = currentState;
            GameBoard = currentState.GetLastBoard();
            NextMoveByRed = currentState.LastMoveBy != ECellState.R;
            currentState.IsFinished = false;
            currentState.Winner = null;
        }
        else
        {
            CurrentState = new GameState(configuration, null, player1Name, player2Name);
            GameBoard = JsonArrayHelper.GetEmptyBoard(configuration);
        }

        if (configuration.Player1Type == EPlayerType.Ai || configuration.Player2Type == EPlayerType.Ai)
        {
           AiPlayer = new MinMaxAiPlayer();
        }
    }
    
    public bool IsCurrentPlayerAi() => NextMoveByRed ? // red is player1
        GameConfig.Player1Type == EPlayerType.Ai : GameConfig.Player2Type == EPlayerType.Ai;
    
    public (int x, int y) ProcessAiMove()
    {
        if (AiPlayer == null)
            throw new InvalidOperationException("AI not initialized");

        int x = AiPlayer.ChooseMove(
            GetBoard(),
            NextMoveByRed,
            GameConfig
        );

        return ProcessMove(x);
    }


    private (int x, int y) GetDirection(int directionIndex) =>
        directionIndex switch
        {
            0 => (-1, -1), // diagonal left
            1 => (0, -1), //vertical
            2 => (1, -1), // diagonal right
            3 => (1, 0), // horizontal
            _ => (0, 0)
        };
    
    private int WrapX(int x)
    {
        int width = GameBoard.GetLength(0);
        if (x < 0) return x + width;
        if (x >= width) return x - width;
        return x;
    }

    private bool GetFalseIfNoEmptyCells()
    {
        bool allNotEmpty = true;

        for (int i = 0; i < GameBoard.GetLength(0); i++)
        {
            for (int j = 0; j < GameBoard.GetLength(1); j++)
            {
                if (GameBoard[i, j] == ECellState.Empty)
                {
                    allNotEmpty = false;
                    break;
                }
            }
        }
        return allNotEmpty;
    }

    
    private (int x, int y) FlipDirection((int x, int y) direction) => (-direction.x, -direction.y);
    public ECellState GetWinner(int x, int y)
    {
        if (GetFalseIfNoEmptyCells()) return ECellState.DRAW;

          if (GameBoard[x, y] == ECellState.Empty) return ECellState.Empty;  // sanity check
          
          for (int dirIndex = 0; dirIndex < 4; dirIndex++)
          {
              var (dirX, dirY) = GetDirection(dirIndex);

              int count = 0;
              var nextX = x;
              var nextY = y;
              
              while (BoardCoordinatesAreValid(nextX, nextY) &&
                     SameCellState(x, y, nextX, nextY) && count < GameConfig.WinCondition)
              {
                  count++;
                  nextX = WrapX(nextX + dirX);
                  nextY += dirY;
              }

              if (count < GameConfig.WinCondition)
              {
                  (dirX, dirY) = FlipDirection((dirX, dirY));
                  
                  nextX = WrapX(x + dirX);
                  nextY = y + dirY;
                  
                  while (BoardCoordinatesAreValid(nextX, nextY) &&
                         SameCellState(x, y, nextX, nextY) && count
                         < GameConfig.WinCondition)
                  {
                      count++;
                      nextX = WrapX(nextX + dirX);
                      nextY += dirY;
                  }
              }
              
              
              if (count == GameConfig.WinCondition)
              {
                  return GameBoard[x, y] == ECellState.R ? 
                      ECellState.RWIN : ECellState.YWIN;
              }
          }
          
          return ECellState.Empty;
    }

    private bool BoardCoordinatesAreValid(int x, int y)
    {   
        if (x < 0 || x >= GameBoard.GetLength(0)) return false;
        if (y < 0 || y >= GameBoard.GetLength(1)) return false;
        return true;
    }

    private bool SameCellState(int x, int y, int nextX, int nextY)
    {
        return GameBoard[x, y] == GameBoard[nextX, nextY];
    }

    public List<ECellState[][]> GetGameStateBoardList()
    {
        return CurrentState.BoardSnapshots;
    }
    
    public ECellState[,] GetBoard()
    {
        // need to return a copy because if you just write return Gameboard then it
        // returns the original gameboard that might be messed with
        var gameBoardCopy = new ECellState[GameConfig.BoardWidth, GameConfig.BoardHeight];
        Array.Copy(GameBoard, gameBoardCopy, GameBoard.Length);
        return gameBoardCopy;
    }
    
    public bool IsNextPlayerRed() => NextMoveByRed;
    
    public (int x, int y) ProcessMove(int x)
    {
        var y = FindDropRow(GameBoard, x);
        if (y == -1) return (x, -1);
        var placed = NextMoveByRed ? ECellState.R : ECellState.Y;
        GameBoard[x, y] = placed;

        CurrentState.LastMoveBy = placed;
        NextMoveByRed = !NextMoveByRed;
        CurrentState.BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(GameBoard));
        return (x, y);
    }
    
    private int FindDropRow(ECellState[,] board, int cellIndex)
    {
        int height = board.GetLength(1);
        for (int y = height - 1; y >= 0; y--)
        {
            if (board[cellIndex, y] == ECellState.Empty)
            {
                return y;
            }
        } 
        return -1;
    }
    




}