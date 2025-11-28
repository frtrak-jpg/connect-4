using System.Text.RegularExpressions;
using BusinessLogicLayer;
using ConsoleUI;

namespace ConsoleApp;

public class GameController
{
    private GameBrain GameBrain { get; set; }
    // private GameConfig GameConfig { get; set; }
    public GameController(GameConfig gameConfig)
    {
        
        GameBrain = new GameBrain(gameConfig, "P1",
            "P2");
    }
    public void GameLoop()
    {
        // Game loop logic here
        // get the user move
        // update the gamebrain state
        // draw out the ui
        // when game over, stop
        
        bool gameOver = false;
        do
        {   
            Console.Clear();
            Ui.DrawBoard(GameBrain.GetBoard());
            Ui.ShowNextPlayer(GameBrain.IsNextPlayerX());
            
            Console.Write("Choose a column: ");
            var input = Console.ReadLine();
            
            if (input?.ToLower() == "x")
            {
                gameOver = true;
            }
            
            if (input == null) continue;
            
            if (int.TryParse(input, out int x))
            {
                var gameBoard = GameBrain.GetBoard();
                if (x < 1 || x > gameBoard.GetLength(0)) continue;
                
                int y = GameBrain.ProcessMove(x - 1);
                if (y == -1 || y > gameBoard.GetLength(1)) continue;
                
                var winner = GameBrain.GetWinner(x - 1, y);
                
                if (winner != ECellState.Empty)
                {
                    Ui.DrawBoard(gameBoard);
                    Ui.WriteWinner(winner);
                    break;
                }
            }
        } while (!gameOver);
    }
}