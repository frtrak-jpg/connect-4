using BusinessLogicLayer;
using ConsoleUI;
using MenuSystem;

namespace ConsoleApp;

public class PlayerTypesController
{
    private readonly GameConfig _cfg;

    public PlayerTypesController(GameConfig cfg)
    {
        _cfg = cfg;
    }

    public MenuResult Run()
    {
        var current = $"{Ui.GetPlayerStringRepresentation(_cfg.Player1Type)} vs {Ui.GetPlayerStringRepresentation(_cfg.Player2Type)}";
        var menu = new Menu($"Player Types: Current {current}", EMenuLevel.Deep);

        menu.AddMenuItem("Ai vs Ai", () =>
        {
            _cfg.Player1Type = EPlayerType.Ai;
            _cfg.Player2Type = EPlayerType.Ai;
            return new MenuResult(EMenuAction.Back);
        });

        menu.AddMenuItem("Human vs Human", () =>
        {
            _cfg.Player1Type = EPlayerType.Human;
            _cfg.Player2Type = EPlayerType.Human;
            return new MenuResult(EMenuAction.Back);
        });

        menu.AddMenuItem("Ai vs Human", () =>
        {
            _cfg.Player1Type = EPlayerType.Ai;
            _cfg.Player2Type = EPlayerType.Human;
            return new MenuResult(EMenuAction.Back);
        });

        return menu.Run() ?? new MenuResult(EMenuAction.Back);
    }
}