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
        while (true)
        {
            var newGameMenu = new Menu("New Game", EMenuLevel.Second);

            newGameMenu.AddMenuItem($"Pick a pre-existing settings configuration; Current: {CurrentConfig.Name}", () =>
            {
                return PickPreExistingGame();
            });

            newGameMenu.AddMenuItem("Manual Settings", () =>
            {
                var manual = new ManualSettingsController(CurrentConfig);
                var menuResult = manual.Run();

                if (menuResult != null && menuResult.Action == EMenuAction.Start)
                {
                    StartGame();
                    return new MenuResult(EMenuAction.MainMenu);
                }

                return menuResult ?? new MenuResult(EMenuAction.None);
            });

            var result = newGameMenu.Run();
            if (result == null) continue;

            if (result.Action is EMenuAction.Back or EMenuAction.MainMenu or EMenuAction.Exit)
                return result;
        }
    }

    private MenuResult PickPreExistingGame()
    {
        var list = _cfgRepo.ListAsync().Result;
        var listMenu = MenuBuilder.BuildListMenuStatic(list, "Current Configuration: " + CurrentConfig.Name, EMenuLevel.Deep);

        var pick = listMenu.Run();
        if (pick == null || pick.Action != EMenuAction.Select || string.IsNullOrWhiteSpace(pick.Value))
            return new MenuResult(EMenuAction.None);

        CurrentConfig = _cfgRepo.LoadAsync(pick.Value).Result;
        
        return StartFromPickedMenu();
    }

    private MenuResult StartFromPickedMenu()
    {
        var menu = new Menu($"Current Configuration: {CurrentConfig.Name}", EMenuLevel.Deep);

        menu.AddMenuItem("Start Game", () =>
        {
            StartGame();
            return new MenuResult(EMenuAction.Back);
        });

        return menu.Run() ?? new MenuResult(EMenuAction.Back);
    }

    private void StartGame()
    {
        var gameController = new GameController(CurrentConfig, _stateRepo, _cfgRepo, null);
        gameController.GameLoop();
    }
}
