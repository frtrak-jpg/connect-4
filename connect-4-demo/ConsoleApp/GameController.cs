using System.Text.RegularExpressions;
using BusinessLogicLayer;
using ConsoleUI;

namespace ConsoleApp;

public class GameController
{
    private GameBrain GameBrain { get; set; }
    private int selectedX;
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
        var board =  GameBrain.GetBoard();
        var winner = ECellState.Empty;
        int width = board.GetLength(0); // the amount of rows is y

        selectedX = width / 2;
        
        
        bool gameOver = false;
        do
        {   
            Console.Clear();
            bool nextMoveByRed = GameBrain.IsNextPlayerRed();
            Ui.DrawBoard(GameBrain.GetBoard(), selectedX, nextMoveByRed);
            Ui.ShowNextPlayer(GameBrain.IsNextPlayerRed());
            
            Console.Write("Move around with arrow keys. To put a chip down, press ENTER.");
            
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey pressedKey = keyInfo.Key;
            
            switch (pressedKey)
            {
                case ConsoleKey.LeftArrow:
                    selectedX--;
                    if (selectedX < 0) selectedX = width - 1;
                    break;
                case ConsoleKey.RightArrow:
                    selectedX++;
                    if (selectedX >= width) selectedX = 0;
                    break;
                case ConsoleKey.Enter:
                    int y = GameBrain.ProcessMove(selectedX);
                    if (y == -1) break;

                    winner = GameBrain.GetWinner(selectedX, y);
                    if (winner != ECellState.Empty)
                    {
                        gameOver = true;
                    }
                    break;
            }
        } while (!gameOver);
        // TODO: WORK ON PROPERLY DISPLAYING THE WINNER! 
        var gameBoard = GameBrain.GetBoard();
        Ui.DrawBoard(gameBoard, null, null);
        Ui.WriteWinner(winner);
    }
}