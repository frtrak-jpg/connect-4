using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer;

public class GameConfig : BaseEntity
{
    public int BoardWidth { get; set; } = 7; // 7 columns
    public int BoardHeight { get; set; } = 6; // 6 rows
    public int WinCondition { get; set; } = 4;
    [MaxLength(50)]
    public string Name { get; set; } = "Classical Connect-4 7x6";
    public EPlayerType Player1Type { get; set; } =  EPlayerType.Human;
    public EPlayerType Player2Type { get; set; } =  EPlayerType.Human;
    public override string ToString()
    {
        return Name;
    }

}