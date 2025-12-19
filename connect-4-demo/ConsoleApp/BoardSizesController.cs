using BusinessLogicLayer;
using MenuSystem;

namespace ConsoleApp;

public class BoardSizesController
{
    private readonly GameConfig _cfg;

    public BoardSizesController(GameConfig cfg)
    {
        _cfg = cfg;
    }

    public MenuResult Run()
    {
        
        var menu = new Menu("Board Sizes", EMenuLevel.Deep);
        menu.AddMenuItem($"Board Width: << {_cfg.BoardWidth} >>", () =>
        {
            var v = AskPositiveInt($"Width: << {_cfg.BoardWidth} >>");
            if (v != null)
            {
                _cfg.BoardWidth = v.Value;
                ClampWinConditionIfNeeded();
            }

            return new MenuResult(EMenuAction.None, $"Board Width: << {_cfg.BoardWidth} >>");
        });

        menu.AddMenuItem($"Board Height: << {_cfg.BoardHeight} >>", () =>
        {
            var v = AskPositiveInt($"Board Height: << {_cfg.BoardHeight} >>");
            if (v != null)
            {
                _cfg.BoardHeight = v.Value;
                ClampWinConditionIfNeeded();
            }

            return new MenuResult(EMenuAction.None, $"Board Height: << {_cfg.BoardHeight} >>");
        });

        menu.AddMenuItem($"Win Condition: << {_cfg.WinCondition} >>", () =>
        {
            var v = AskPositiveInt($"Win Condition: << {_cfg.WinCondition} >>");
            if (v != null) _cfg.WinCondition = v.Value;

            return new MenuResult(EMenuAction.None, $"Win Condition: << {_cfg.WinCondition} >>");
        });

        
        return menu.Run() ?? new MenuResult(EMenuAction.Back);
    }
    
    private void ClampWinConditionIfNeeded()
    {
        var maxWin = Math.Min(_cfg.BoardWidth, _cfg.BoardHeight);
        if (_cfg.WinCondition <= maxWin) return;

        Console.Clear();
        Console.WriteLine("Win Condition is too large for the new board size.");
        Console.WriteLine($"Max WinCon allowed is {maxWin}. It will be adjusted automatically.");
        _cfg.WinCondition = maxWin;
        Console.WriteLine("Press any key...");
        Console.ReadKey(true);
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
    }
}