namespace BusinessLogicLayer;

public class GameBrain
{
    private ECellState [,] GameBoard { get; set; } // 0 is x; 1 is y
    private GameConfig GameConfig { get; set; }
    private string Player1Name { get; set; }
    private string Player2Name { get; set; }
    private bool NextMoveByX { get; set; } = true;
    
    public GameBrain(GameConfig configuration, string player1Name, string player2Name)
    {
        // x will be with, y will be height
        // need to decide where is the gameboards direction on the x y axis
        // i think we will go in all positives x pos; y pos
        // 0:0 bottom left
        GameConfig = configuration;  // need to save the config to access the players etc like whos human, whos ai
        Player1Name = player1Name;
        Player2Name = player2Name;
        GameBoard = new ECellState[configuration.BoardWidth, configuration.BoardHeight];
    }

    public GameConfig GetConfig()
    {
        return GameConfig;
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
              if (count == GameConfig.WinCondition) return GameBoard[x, y] == ECellState.R ? 
                  ECellState.RWIN : ECellState.YWIN;
          }
            
          
          return ECellState.Empty;
    }

    public bool BoardCoordinatesAreValid(int x, int y)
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
    
    public bool IsNextPlayerX() => NextMoveByX;
    
    public int ProcessMove(int x)
    {
        var y = FindNotEmptyCell(x);
        if (y != -1)
        {
            GameBoard[x, y] = NextMoveByX ? ECellState.R : ECellState.Y;
            NextMoveByX = !NextMoveByX;
        }
        return y;
    }

    /*public void GetNextMove(int x, int y)
    {
        // if (FindNotEmptyCell(x) != null)
        // {
        //     GameBoard[x, y] = NextMoveByX ? ECellState.R : ECellState.Y;
        //     NextMoveByX = !NextMoveByX;
        // }
        
        if (GameBoard[x, y] == ECellState.Empty)
        {
            GameBoard[x, y] = NextMoveByX ? ECellState.R : ECellState.Y;
            NextMoveByX = !NextMoveByX;
        }
    }*/
    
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