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
            Ui.DisplayMoveCount(GameBrain.GetGameStateBoardList());

            Console.Write("Move around with arrow keys. To put a chip down, press ENTER. To save the game, press S. To exit, press E");
            if (GameBrain.IsCurrentPlayerAi())
            {
                var (ax, ay) = GameBrain.ProcessAiMove();
                if (ay == -1) break;
                selectedX = ax; 
                winner = GameBrain.GetWinner(selectedX, ay);
                
                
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
                        SaveFlow();
                    break;
                    case ConsoleKey.E:
                        if (ExitFlow()) gameOver = true;
                        break;
                    case ConsoleKey.Enter:
                        var (x, y) = GameBrain.ProcessMove(selectedX);
                        if (y == -1) break;
                        
                        winner = GameBrain.GetWinner(x, y);
                        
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
            
            Console.WriteLine("Press ENTER to exit. Press S to Save");
            
            if (pressedKey == ConsoleKey.Enter)
            {
                loop = false;
            }

            if (pressedKey == ConsoleKey.S)
            {
                Console.Clear();
                Console.WriteLine("Name your game. Leave empty for default");
                var userInput = Console.ReadLine();
                
                GameState gameState = GameBrain.CurrentState;
                gameState.IsFinished = true;
                if (winner == ECellState.RWIN)
                {
                    gameState.Winner = gameState.Player1Name;
                }
                else if (winner == ECellState.YWIN)
                {
                    gameState.Winner = gameState.Player2Name;
                }
                
                _repoGameStateRepo.SaveAsync(gameState, userInput, null).Wait();
                Ui.ImitateSavingScreen();
            }
        }
    }

    private void SaveFlow()
{
    var saveMenu = new Menu("Do you want to Save?", EMenuLevel.Special);
    saveMenu.AddMenuItem("No", () => new MenuResult(EMenuAction.Back, "No"));
    saveMenu.AddMenuItem("Yes", () =>
    {
        return Ui.NameYourGame();
    });

    var result = saveMenu.Run();

    if (result == null) return;
    if (string.Equals(result.Value, "No", StringComparison.OrdinalIgnoreCase)) return;

    var gameState = GameBrain.CurrentState;
    _repoGameStateRepo.SaveAsync(gameState, result.Value, null).Wait();

    Ui.ImitateSavingScreen();
    
}

private bool ExitFlow()
{
    Console.Clear();
    var exitMenu = new Menu("Do you want to Exit?", EMenuLevel.Special);

    exitMenu.AddMenuItem("Cancel", () => null);

    exitMenu.AddMenuItem("Exit and Save", () =>
    {
        return Ui.NameYourGame();
    });

    exitMenu.AddMenuItem("Exit", () => new MenuResult(EMenuAction.MainMenu));

    var menuResult = exitMenu.Run();
    if (menuResult == null) return false;
    
    if (menuResult.Value != null && menuResult.Action == EMenuAction.Select)
    {
        var gameState = GameBrain.CurrentState;
        _repoGameStateRepo.SaveAsync(gameState, menuResult.Value, null).Wait();

        Ui.ImitateSavingScreen();
    }
    
    return true;
}

}