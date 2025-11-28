
namespace BusinessLogicLayer;

public class GameBrain
{
    private ECellState [,] GameBoard { get; set; } // 0 is x; 1 is y
    private GameConfig GameConfig { get; set; }
    private string Player1Name { get; set; }
    private string Player2Name { get; set; }
    private bool NextMoveByRed { get; set; } = true;
    private GameState CurrentState { get; set; }  
    public GameBrain(GameConfig configuration, string player1Name, string player2Name, GameState? currentState = null)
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
            GameBoard = JsonArrayHelper.ToGameboard(currentState.BoardSnapshots[^1]);
            //NextMoveByRed = (currentState.Moves[^1].MoveBy != ECellState.R);
        }
        else
        {
            GameBoard = new ECellState[configuration.BoardWidth, configuration.BoardHeight];
            CurrentState = new GameState(configuration, GameBoard);
        }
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
    
    private (int x, int y) FlipDirection((int x, int y) direction) => (-direction.x, -direction.y);
    public ECellState GetWinner(int x, int y)
    {
        var boardWidth = GameBoard.GetLength(0);
        var boardHeight = GameBoard.GetLength(1);
        
          if (GameBoard[x, y] == ECellState.Empty) return ECellState.Empty;  // sanity check
          
          for (int dirIndex = 0; dirIndex < 4; dirIndex++)
          {
              var (dirX, dirY) = GetDirection(dirIndex);

              int count = 0;
              var nextX = x;
              var nextY = y;
              
              
              
              while (BoardCoordinatesAreValid(nextX, nextY) &&
                     SameCellState(x, y, nextX, nextY) && count <= GameConfig.WinCondition)
              {
                  count++;
                  nextX += dirX;
                  nextY += dirY;

                  if (nextX == boardWidth)
                  {
                      while (BoardCoordinatesAreValid(nextX, nextY) &&
                             SameCellState(x, y, nextX, nextY) && count <= GameConfig.WinCondition)
                      {
                          count++;
                          nextX += + dirX - boardWidth;
                      }
                  }
                  
              }

              if (count < GameConfig.WinCondition)
              {
                  (dirX, dirY) = FlipDirection((dirX, dirY));
                  
                  nextX = x + dirX;
                  nextY = y + dirY;
                  while (BoardCoordinatesAreValid(nextX, nextY) &&
                         SameCellState(x, y, nextX, nextY) && count
                         <= GameConfig.WinCondition)
                  {
                      count++;
                      nextX += dirX;
                      nextY += dirY;
                  }
              }
              
              
              if (count == GameConfig.WinCondition)
              {
                  CurrentState.IsFinished = true;
                  return GameBoard[x, y] == ECellState.R ? 
                      ECellState.RWIN : ECellState.YWIN;
              }
          }

          CurrentState.IsFinished = false;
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
    
    public ECellState[,] GetBoard()
    {
        // need to return a copy because if you just write return Gameboard then it
        // returns the original gameboard that might be messed with
        var gameBoardCopy = new ECellState[GameConfig.BoardWidth, GameConfig.BoardHeight];
        Array.Copy(GameBoard, gameBoardCopy, GameBoard.Length);
        return gameBoardCopy;
    }
    
    public bool IsNextPlayerX() => NextMoveByRed;
    
    public int ProcessMove(int x)
    {
        var y = FindNotEmptyCell(x);
        if (y != -1)
        {
            GameBoard[x, y] = NextMoveByRed ? ECellState.R : ECellState.Y;
            var move = new Move(x, y, NextMoveByRed);
            //CurrentState.Moves?.Add(move);
            NextMoveByRed = !NextMoveByRed;
        }
        return y;
    }
    
    private int FindNotEmptyCell(int cellIndex)
    {
        for (int y = GameBoard.GetLength(1) - 1; y >= 0; y--)
        {
            if (GameBoard[cellIndex, y] == ECellState.Empty)
            {
                return y;
            }
        } 
        return -1;
    }

}