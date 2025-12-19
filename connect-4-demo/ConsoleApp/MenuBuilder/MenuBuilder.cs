using System.Text.RegularExpressions;
using BusinessLogicLayer;
using ConsoleApp;
using ConsoleUI;
using DAL;

namespace MenuSystem;

public static class MenuBuilder
{
    
    public static Menu BuildListMenuStatic(List<(string id, string desc)> list, Menu menu, string display)
    {
        var items = list;
        
        if (items.Count == 0)
        {
            menu.AddMenuItem($"{display}", () => { return new MenuResult(EMenuAction.None);});
            return menu;
        }

        foreach (var (id, desc) in items)
            menu.AddMenuItem(desc, () => { return new MenuResult(
                EMenuAction.Select, id);});

        return menu;
    }
    
    public static Menu ManualSettings(GameConfig cfg, IRepoGameState<GameState> repoGs, IRepoGameConfig<GameConfig> repoCfg)
    {
        var menu = new Menu("Manual Settings", EMenuLevel.Deep);
        
        menu.AddMenuItem(
            $"Board Sizes: Current {cfg.BoardWidth}x{cfg.BoardHeight}; Win {cfg.WinCondition}",
            () =>
            {
                var res = new BoardSizesController(cfg).Run();
                if (res?.Action is EMenuAction.MainMenu or EMenuAction.Exit) return res;
                
                return new MenuResult(
                    EMenuAction.None,
                    $"Board Sizes: Current {cfg.BoardWidth}x{cfg.BoardHeight}; Win {cfg.WinCondition}"
                );
            });
        
        menu.AddMenuItem(
            $"Player Types: {Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type)}",
            () =>
            {
                var res = GetPlayerTypes(cfg).Run();
                if (res == null) return null;
                if (res.Action is EMenuAction.Exit or EMenuAction.MainMenu) return res;

                return new MenuResult(
                    EMenuAction.None,
                    $"Player Types: {Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type)}"
                );
            });


        menu.AddMenuItem("Start Game", () =>
        {
            if (!ValidateConfig(cfg, out var error))
            {
                Console.Clear();
                Console.WriteLine(error);
                Console.WriteLine("Press any key...");
                Console.ReadKey(true);
                return new MenuResult(EMenuAction.None);
            }

            var gmController = new GameController(cfg, repoGs, repoCfg, null);
            gmController.GameLoop();
            return new MenuResult(EMenuAction.MainMenu);
        });
        
        return menu;
    }
    
    public static Menu GetPlayerTypes(GameConfig cfg)
    {
        var current = $"{Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type)}";
        var menu = new Menu($"Player Types: Current {current}", EMenuLevel.Deep);
        
        menu.AddMenuItem("Ai vs Ai", () =>
        {
            cfg.Player1Type = EPlayerType.Ai;
            cfg.Player2Type = EPlayerType.Ai;
            current = Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type);
            return new MenuResult(EMenuAction.Back);
        });

        menu.AddMenuItem("Human vs Human", () =>
        {
            cfg.Player1Type = EPlayerType.Human;
            cfg.Player2Type = EPlayerType.Human;
            current = Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type);
            return new MenuResult(EMenuAction.Back);
        });
        
        
        menu.AddMenuItem("Ai vs Human", () =>
        {
            cfg.Player1Type = EPlayerType.Ai;
            cfg.Player2Type = EPlayerType.Human;
            current = Ui.GetVersusString(cfg.Player1Type, cfg.Player2Type);
            return new MenuResult(EMenuAction.Back);
        });

        return menu;
    }
    
    private static bool ValidateConfig(GameConfig cfg, out string error)
    {
        if (cfg.BoardWidth <= 0 || cfg.BoardHeight <= 0 || cfg.WinCondition <= 0)
        {
            error = "Invalid configuration: BoardWidth/BoardHeight/WinCondition must be positive numbers.";
            return false;
        }

        var maxWin = Math.Min(cfg.BoardWidth, cfg.BoardHeight);
        if (cfg.WinCondition > maxWin)
        {
            error = $"Invalid configuration: WinCondition ({cfg.WinCondition}) cannot be larger than " +
                    $"min(BoardWidth, BoardHeight) = {maxWin}.";
            return false;
        }

        error = "";
        return true;
    }


    /*public MenuResult Run(GameConfig cfg)
    {
        
        var menu = new Menu("Board Sizes", EMenuLevel.Deep);
        menu.AddMenuItem($"Board Width: << {cfg.BoardWidth} >>", () =>
        {
            var v = AskPositiveInt($"Width: << {cfg.BoardWidth} >>");
            if (v != null) cfg.BoardWidth = v.Value;
            return new MenuResult(EMenuAction.None);
        });

        menu.AddMenuItem($"Board Height: << {cfg.BoardHeight} >>", () =>
        {
            var v = AskPositiveInt($"Board Height: << {cfg.BoardHeight} >>");
            if (v != null) cfg.BoardHeight = v.Value;
            return new MenuResult(EMenuAction.None);
        });

        menu.AddMenuItem($"Win Condition: << {cfg.WinCondition} >>", () =>
        {
            var v = AskPositiveInt($"Win Condition: << {cfg.WinCondition} >>");
            if (v != null) cfg.WinCondition = v.Value;
            return new MenuResult(EMenuAction.None);
        });
        
        return menu.Run() ?? new MenuResult(EMenuAction.Back);
    }

    private static int? AskPositiveInt(string title)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine(title);
            Console.WriteLine("Enter = keep current");
            Console.Write("> ");

            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return null;

            if (int.TryParse(input, out var value) && value > 0) return value;

            Console.WriteLine("Invalid. Press any key...");
            Console.ReadKey(true);
        }
    }*/
}