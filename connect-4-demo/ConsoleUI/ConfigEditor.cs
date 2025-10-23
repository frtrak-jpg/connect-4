using BusinessLogicLayer;

namespace ConsoleUI;

public static class ConfigEditor
{
    public static GameConfig? CreateConfiguration()
    {
        Console.WriteLine("Configuration name");
        var name = Console.ReadLine() ?? "Default";
    
        Console.WriteLine("Board width: ");
        var width = int.Parse(Console.ReadLine() ?? "7");
    
        Console.WriteLine("Board height: ");
        var height = int.Parse(Console.ReadLine() ?? "6");
    
        Console.WriteLine("Win condition: ");
        var win = int.Parse(Console.ReadLine() ?? "4");
        
        Console.WriteLine("Do you want to save it? yes/no");

        GameConfig? result = null;

        if (Console.ReadLine()?.ToLower() == "yes")
        {
            result = new GameConfig
            {
                Name = name,
                BoardWidth = width,
                BoardHeight = height,
                WinCondition = win
            };
        }
        
        return result;
    }
    public static void PrintCurrentConfiguration(GameConfig gameConfig)
    {
        Console.WriteLine();
        Console.WriteLine("=== Current Configuration ===");
        Console.WriteLine($"Board sizes: {gameConfig.BoardWidth} x {gameConfig.BoardHeight}");
        Console.WriteLine($"Winning condition: Connect {gameConfig.WinCondition} in a row");
        //Console.WriteLine($"Game Time: {gameConfig .GameTime}");
        Console.WriteLine($"Game Mode: {gameConfig.GameMode}");
        Console.WriteLine($"Name: {gameConfig.Name}");
        Console.WriteLine("============================");
        Console.WriteLine();
    }

    public static void ChangeHeight(GameConfig gameConfig)
        => ChangeParameter(gameConfig, "height");
    public static void ChangeWidth(GameConfig gameConfig)
        => ChangeParameter(gameConfig, "width");
    //public static void ChangeTime(GameConfig gameConfig)
    // => ChangeParameter(gameConfig, "time");
    public static void ChangeGameMode(GameConfig gameConfig)
        => ChangeParameter(gameConfig, "mode");
    public static void ChangeGameName(GameConfig gameConfig)
        => ChangeParameter(gameConfig, "name");
    public static void ChangeWinningCon(GameConfig gameConfig)
        => ChangeParameter(gameConfig, "winning condition");



    private static void ChangeParameter(GameConfig gameConfig, string type)
    {
        Console.WriteLine($"Type in the new {type}:");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int newSetting))
        {
            switch (type)
            {
                case "width":
                    if (newSetting >= gameConfig.WinCondition)
                    {
                        gameConfig.BoardWidth = newSetting;
                        Console.WriteLine($"New board width: {gameConfig.BoardWidth}");
                    }
                    break;
                case "height":
                    if (newSetting >= gameConfig.WinCondition)
                    {
                        gameConfig.BoardHeight = newSetting;
                        Console.WriteLine($"New board height: {gameConfig.BoardHeight}");
                    }
                    break;
                case "winning condition":
                    if (newSetting >= 2 && (newSetting <= gameConfig.BoardHeight || newSetting <= gameConfig.BoardWidth))
                    {
                        gameConfig.WinCondition = newSetting;   
                        Console.WriteLine($"New win condition: {newSetting}");
                    }
                    break;
                case "mode":
                {
                    if (newSetting < 0 || newSetting > 9)
                    {
                        Console.WriteLine("Mode must be in range 0..9.");
                        return;
                    }

                    gameConfig.GameMode = newSetting;
                    Console.WriteLine($"Game mode set to {newSetting}.");
                    break;
                }
                /*case "time":
                    {
                        if  (TimeSpan.TryParse(input, out TimeSpan time))
                        
                        break;
                    }*/
                case "name":
                {
                    Console.WriteLine($"Type in the new {type}:");
                    string? name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        gameConfig.Name = name.Trim();
                        Console.WriteLine($"Name: {name}");
                    }
                    break;
                }
                }
                
            }
        }
    }
