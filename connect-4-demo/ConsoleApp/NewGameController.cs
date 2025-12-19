using BusinessLogicLayer;
using DAL;
using MenuSystem;
using ConsoleUI;

namespace ConsoleApp;

public class NewGameController
{
    private readonly IRepoGameConfig<GameConfig> _cfgRepo;
    private readonly IRepoGameState<GameState> _stateRepo;

    public GameConfig CurrentConfig { get; private set; }

    public NewGameController(IRepoGameConfig<GameConfig> cfgRepo, IRepoGameState<GameState> stateRepo, GameConfig current)
    {
        _cfgRepo = cfgRepo;
        _stateRepo = stateRepo;
        CurrentConfig = current;
    }

    public MenuResult? Run()
    {
        var menu = new Menu("New Game", EMenuLevel.Second);

        menu.AddMenuItem($"Pick configuration (current: {CurrentConfig.Name})", () =>
            PickPreExistingGame());

        menu.AddMenuItem("Manual Settings", () =>
        {
            var manualMenu = MenuBuilder.ManualSettings(CurrentConfig, _stateRepo,  _cfgRepo);
            return manualMenu.Run();
        });

        return menu.Run();
    }


    private MenuResult PickPreExistingGame()
    {
        while (true)
        {
            var list = _cfgRepo.ListAsync().Result;
            var menu = new Menu($"Current Configuration: {CurrentConfig.Name}", EMenuLevel.Deep);
            var listMenu = MenuBuilder.BuildListMenuStatic(
                list, menu, "No configurations found"
            );

            var pick = listMenu.Run();
            if (pick == null) continue;
            
            if (pick.Action is EMenuAction.Back or EMenuAction.MainMenu or EMenuAction.Exit)
                return pick;

            if (pick.Action != EMenuAction.Select || string.IsNullOrWhiteSpace(pick.Value))
                continue;

            CurrentConfig = _cfgRepo.LoadAsync(pick.Value).Result;

            var startMenuResult = StartFromPickedMenu();

            if (startMenuResult.Action == EMenuAction.Back)
                continue;

            return startMenuResult;
        }
    }

    private MenuResult StartFromPickedMenu()
    {
        var menu = new Menu($"Current Configuration: {CurrentConfig.Name}", EMenuLevel.Deep);

        menu.AddMenuItem("Start Game", () =>
        {
            StartGame();
            return new MenuResult(EMenuAction.MainMenu);
        });

        return menu.Run() ?? new MenuResult(EMenuAction.Back);
    }

    private void StartGame()
    {
        
        if (CurrentConfig.BoardWidth <= 0 || CurrentConfig.BoardHeight <= 0 || CurrentConfig.WinCondition <= 0)
        {
            Console.Clear();
            Console.WriteLine("Invalid configuration: BoardWidth/BoardHeight/WinCondition must be positive numbers.");
            Console.WriteLine("Press any key...");
            Console.ReadKey(true);
            return;
        }

        var maxWin = Math.Min(CurrentConfig.BoardWidth, CurrentConfig.BoardHeight);
        if (CurrentConfig.WinCondition > maxWin)
        {
            Console.Clear();
            Console.WriteLine($"Invalid configuration: WinCondition ({CurrentConfig.WinCondition}) cannot be larger than {maxWin}.");
            Console.WriteLine("Press any key...");
            Console.ReadKey(true);
            return;
        }
        
        var gameController = new GameController(CurrentConfig, _stateRepo, _cfgRepo, null);
        gameController.GameLoop();
    }
}
