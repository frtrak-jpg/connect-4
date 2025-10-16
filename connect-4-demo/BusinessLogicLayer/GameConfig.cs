namespace BusinessLogicLayer;

public class GameConfig
{
    public int BoardWidth { get; set; } = 7; // 7 columns
    public int BoardHeight { get; set; } = 6; // 6 rows
    public int WinCondition { get; set; } = 4;
    // public TimeSpan GameTime { get;set; } = TimeSpan.Zero;
    public int GameMode {get; set;}
    public string Name { get; set; } = "Connect-4";
    // public static GameConfig GetConfig()
    // {
    //     return new GameConfig();
    // }
}