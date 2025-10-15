using System.Text.RegularExpressions;
using BLL;
using ConsoleUI;

namespace ConsoleApp;

public class GameController
{
    private GameBrain GameBrain { get; set; }
    
    Regex choicePattern = new Regex("/s*/d+/s*/,/s*/d+/s*");
    
    public GameController()
    {
        GameBrain = new GameBrain(new GameConfig(), "P1",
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
            
            
            // draw the board!
            
            Ui.DrawBoard(GameBrain.GetBoard());
            Ui.ShowNextPlayer(GameBrain.IsNextPlayerX());
            Console.Write("Choice: x,y ");
            var input = Console.ReadLine();
            
            if (input?.ToLower() == "x")
            {
                gameOver = true;
            }
            // todo validate input
            if (input == null) continue;
    
            if (!choicePattern.IsMatch(input))
            {
                continue;
            }
            
            var parts = input.Split(",");
        
            if (int.TryParse(parts[0].Trim(), out var x) &&
                int.TryParse(parts[1].Trim(), out var y))
            {
                GameBrain.GetNextMove(x - 1, y - 1); 
                var winner = GameBrain.GetWinner(x - 1, y - 1);
                    // should be in ui
                if (winner != ECellState.Empty)
                {
                    Console.WriteLine("Winner: " + (winner == ECellState.RWIN ? "R" : "Y"));
                    break;
                }
            }
            
            
            
            /*if (parts.Length == 2)
            {
                if (int.TryParse(parts[0].Trim(), out var x) &&
                    int.TryParse(parts[1].Trim(), out var y))
                {
                    GameBrain.GetNextMove(x - 1, y - 1); 
                    var winner = GameBrain.GetWinner(x - 1, y - 1);
                    // should be in ui
                    if (winner != ECellState.Empty)
                    {
                        Console.WriteLine("Winner: " + (winner == ECellState.RWIN ? "R" : "Y"));
                        break;
                    }
                }
                
                
            }*/

            
        } while (!gameOver);
    }
}