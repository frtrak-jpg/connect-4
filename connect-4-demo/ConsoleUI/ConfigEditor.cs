using BusinessLogicLayer;

namespace ConsoleUI;

public static class ConfigEditor
{
    public static void PrintCurrentConfiguration(GameConfig gameConfig)
    {
        Console.WriteLine();
        Console.WriteLine("=== Current Configuration ===");
        Console.WriteLine($"Board sizes: {gameConfig.BoardWidth} x {gameConfig.BoardHeight}");
        Console.WriteLine($"Winning condition: Connect {gameConfig.WinCondition} in a row");
        Console.WriteLine($"Game Time: {gameConfig .GameTime}");
        Console.WriteLine($"Game Mode: {gameConfig.GameMode}");
        Console.WriteLine($"Name: {gameConfig.Name}");
        Console.WriteLine("============================");
        Console.WriteLine();
    }

    public static void ChangeHeight(GameConfig gameConfig)
    {
        ChangeParameter(gameConfig, "height");
    }

    public static void ChangeWidth(GameConfig gameConfig)
    {
        ChangeParameter(gameConfig, "width");
    }

    /*public static void ChangeTime(GameConfig gameConfig)
    {
        ChangeBoardSize(gameConfig, "time");
    }*/
    
    public static void ChangeWinningCon(GameConfig gameConfig)
    {
        ChangeParameter(gameConfig, "winning condition");
    }

    private static void ChangeParameter(GameConfig gameConfig, string type)
    {
        Console.WriteLine($"Type in the new {type}:");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int newSetting))
        {
            switch (type)
            {
                case "width":
                    gameConfig.BoardWidth = newSetting;
                    break;
                case "height":
                    gameConfig.BoardHeight = newSetting;
                    break;
                case "winning condition":
                    gameConfig.WinCondition = newSetting;
                    break;
                
            }
        }
    }
}