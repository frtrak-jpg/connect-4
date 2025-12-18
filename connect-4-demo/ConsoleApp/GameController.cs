using System.Text.RegularExpressions;
using BusinessLogicLayer;
using ConsoleUI;
using DAL;
using MenuSystem;

namespace ConsoleApp;

public class GameController
{
    private readonly IRepoGameState<GameState> _repoGameStateRepo;
    private readonly IRepoGameConfig<GameConfig> _repoGameConfigRepo;
    private GameBrain GameBrain { get; set; }
    private GameState GameState { get; set; }
    private GameConfig GameConfig { get; set; }
    private int selectedX;
    public GameController(GameConfig gameConfig, IRepoGameState<GameState> gameStateRepo, IRepoGameConfig<GameConfig> repoGameConfig
    , GameState? gameState)
    {
        _repoGameStateRepo = gameStateRepo;
        _repoGameConfigRepo = repoGameConfig;
        GameConfig = gameConfig;
        GameState = gameState ?? new GameState(gameConfig);
        GameBrain = new GameBrain(GameConfig, "P1",
            "P2", GameState);
    }

    public void GameLoop()
    {
        // Game loop logic here
        // get the user move
        // update the gamebrain state
        // draw out the ui
        // when game over, stop
        var board = GameBrain.GetBoard();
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

            Console.Write("Move around with arrow keys. To put a chip down, press ENTER. To save the game, press S. To exit, press ESC");
            if (GameBrain.IsCurrentPlayerAi())
            {

                int y = GameBrain.ProcessAiMove();
                winner = GameBrain.GetWinner(selectedX, y);
                
                if (winner != ECellState.Empty)
                {
                    Console.Clear();
                    WinnerLoop(winner, GameBrain.GetBoard());
                    gameOver = true;
                }

                Thread.Sleep(300);
            }
            else
            {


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
                    case ConsoleKey.S:
                        Console.Clear();
                        
                    // save
                    // 
                    break;
                    case ConsoleKey.Escape:
                        break;
                    case ConsoleKey.Enter:
                        int y = GameBrain.ProcessMove(selectedX);
                        if (y == -1) break;
                        Ui.DisplayMoveCount(GameBrain.GetGameStateBoardList());
                        winner = GameBrain.GetWinner(selectedX, y);

                        if (winner != ECellState.Empty)
                        {
                            Console.Clear();
                            var gameBoard = GameBrain.GetBoard();
                            WinnerLoop(winner, gameBoard);
                            gameOver = true;
                        }
                        break;
                }
            }
            
        }while (!gameOver) ;
    }
    

    private void WinnerLoop(ECellState winner, ECellState[,] gameBoard)
    {
        var loop = true;
        while (loop)
        {
            Ui.DrawBoard(gameBoard, null, null);
            
            Ui.WriteWinner(winner);
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey pressedKey = keyInfo.Key;
            
            Console.WriteLine("Press ENTER to exit...");
            
            if (pressedKey == ConsoleKey.Enter)
            {
                loop = false;
            }
        }
    }

    private void AddBoardSnapshot()
    {
        GameState.BoardSnapshots.Add(JsonArrayHelper.ToJaggedArray(GameBrain.GetBoard()));
    }

    private bool PromptYesNo(string title, string question)
    {
        Console.Clear();
        Console.WriteLine(title);
        Console.WriteLine();
        Console.WriteLine(question);
        Console.WriteLine();
        Console.WriteLine("[Y] Yes [N] No");

        while (true)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Y) return true;
            if (key == ConsoleKey.N) return false;
        }
    }

    private string SaveFlow()
    {
        
        Console.Clear();
        Console.WriteLine("Name your game (leave empty for default):");
        var gameName = Console.ReadLine();

        AddBoardSnapshot();
        
        var saveId = _repoGameStateRepo.SaveAsync(GameState, gameName, null).Result;

        Console.WriteLine();
        Console.WriteLine("Saved! Press any key to continue...");
        Console.ReadKey(true);
        return saveId;
    }

}