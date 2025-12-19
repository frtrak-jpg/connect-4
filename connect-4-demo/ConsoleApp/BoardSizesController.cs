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
            if (v != null) _cfg.BoardWidth = v.Value;

            return new MenuResult(EMenuAction.None, $"Board Width: << {_cfg.BoardWidth} >>");
        });

        menu.AddMenuItem($"Board Height: << {_cfg.BoardHeight} >>", () =>
        {
            var v = AskPositiveInt($"Board Height: << {_cfg.BoardHeight} >>");
            if (v != null) _cfg.BoardHeight = v.Value;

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