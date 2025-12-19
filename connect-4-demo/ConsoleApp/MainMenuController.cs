using BusinessLogicLayer;
using DAL;
using MenuSystem;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleApp;

public class MainMenuController
{
    private readonly IServiceProvider _sp;
    private GameConfig _currentCfg;

    public MainMenuController(IServiceProvider sp)
    {
        _sp = sp;
        _currentCfg = new GameConfig();
    }

    public void Run()
    {
        while (true)
        {
            var mainMenu = new Menu("CONNECT-4", EMenuLevel.First);

            mainMenu.AddMenuItem("Configurations", () =>
            {
                using var scope = _sp.CreateScope();
                var cfgRepo = scope.ServiceProvider.GetRequiredService<IRepoGameConfig<GameConfig>>();

                var cfgController = new ConfigurationsController(cfgRepo);
                var res = cfgController.Run();
                if (res == null) return new MenuResult(EMenuAction.None);
                if (res.Action == EMenuAction.Select && res.Value != null)
                {
                    var conf = cfgRepo.LoadAsync(res.Value).Result;
                    var menu = cfgController.BuildConfigDetailsMenu(conf);
                    menu.Run();
                }
                return new MenuResult(EMenuAction.None);
            });
            
            mainMenu.AddMenuItem("Saved Games", () =>
            {
                using var scope = _sp.CreateScope();
                var stateRepo = scope.ServiceProvider.GetRequiredService<IRepoGameState<GameState>>();
                var cfgRepo = scope.ServiceProvider.GetRequiredService<IRepoGameConfig<GameConfig>>();

                var continueController = new ContinueGameController(stateRepo);
                var game = continueController.Run();
                
                if (game == null) return new MenuResult(EMenuAction.None);
                
                var gameController = new GameController(game.GameConfig, stateRepo, cfgRepo, game);
                gameController.GameLoop();

                _currentCfg = game.GameConfig;
                return new MenuResult(EMenuAction.None);
            });
            
            
            mainMenu.AddMenuItem("New Game", () =>
            {
                using var scope = _sp.CreateScope();
                var cfgRepo = scope.ServiceProvider.GetRequiredService<IRepoGameConfig<GameConfig>>();
                var stateRepo = scope.ServiceProvider.GetRequiredService<IRepoGameState<GameState>>();

                var newGame = new NewGameController(cfgRepo, stateRepo, _currentCfg);
                var res = newGame.Run();

                if (newGame.CurrentConfig != null)
                {
                    _currentCfg = newGame.CurrentConfig;   
                }

                return res;
            });

            var res = mainMenu.Run();
            if (res == null) continue;

            if (res.Action == EMenuAction.Exit) return;
        }
    }
}
