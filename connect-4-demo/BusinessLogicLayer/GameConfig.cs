namespace BusinessLogicLayer;

public class GameConfig
{
    public string GameConfigId { get; set; } = "1";
    public int BoardWidth { get; set; } = 7; // 7 columns
    public int BoardHeight { get; set; } = 6; // 6 rows
    public int WinCondition { get; set; } = 4;
    //public TimeSpan GameTime { get;set; } = TimeSpan.FromMinutes(5);
    public int GameMode {get; set;}
    public string Name { get; set; } = "Classical Connect-4 7x6";
    public EPlayerType Player1Type { get; set; } 
    public EPlayerType Player2Type { get; set; }
    
    // public static GameConfig GetConfig()
    // {
    //     return new GameConfig();
    // }
}