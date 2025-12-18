using BusinessLogicLayer;
using ConsoleUI;
using MenuSystem;

namespace ConsoleApp;

public class ManualSettingsController
{
    private readonly GameConfig _cfg;

    public ManualSettingsController(GameConfig cfg)
    {
        _cfg = cfg;
    }

    public MenuResult? Run()
    {
        while (true)
        {
            var menu = new Menu("Manual Settings", EMenuLevel.Deep);

            menu.AddMenuItem($"Board Sizes: Current {_cfg.BoardWidth}x{_cfg.BoardHeight}; Win {_cfg.WinCondition}", () =>
            {
                var board = new BoardSizesController(_cfg);
                return board.Run();
            });

            var p1 = Ui.GetPlayerStringRepresentation(_cfg.Player1Type);
            var p2 = Ui.GetPlayerStringRepresentation(_cfg.Player2Type);
            menu.AddMenuItem($"Player Types; Current: {p1} vs {p2}", () =>
            {
                var players = new PlayerTypesController(_cfg);
                return players.Run();
            });

            menu.AddMenuItem("Start Game", () => new MenuResult(EMenuAction.Select, "START"));

            var res = menu.Run();
            if (res == null) continue;

            if (res.Action is EMenuAction.Back or EMenuAction.MainMenu or EMenuAction.Exit)
                return res;

            if (res.Action == EMenuAction.Select && res.Value == "START")
                return res;
        }
    }
}