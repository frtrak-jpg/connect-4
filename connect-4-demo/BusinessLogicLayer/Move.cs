
namespace BusinessLogicLayer;

public class Move(int row, int column, bool nextMove)
{
   // public int MoveNumber { get; set; }
    //public int Player { get; set; }
    public ECellState MoveBy { get; set; } = nextMove ? ECellState.R : ECellState.Y;
    public int Column { get; set; } = column;
    public int Row { get; set; } = row;
    public DateTime At { get; set; } =  DateTime.Now;
}