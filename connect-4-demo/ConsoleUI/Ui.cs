using System;
using System.Text;
using BusinessLogicLayer;


namespace ConsoleUI;

public static class Ui
{
    //TODO:make configurations be able to choose colours
    public const string Red    = "\x1b[31m";
    public const string Yellow = "\x1b[33m";
    public const string Reset  = "\x1b[0m";
    
    public static void DrawBoard(ECellState[,] gameBoard)
    {
        for (int x = 0; x < gameBoard.GetLength(0); x++)
        {
            Console.Write("|" + GetNumberRepresentation(x + 1));
        }
        Console.WriteLine(); 
        
        for (int y = 0; y < gameBoard.GetLength(1); y++)
        {
            
            for (int x = 0; x < gameBoard.GetLength(0); x++)
            {
                if (x == 0)
                {
                    Console.Write("+---+");
                }
                else{Console.Write("---+");}
            }
            
            Console.WriteLine();
            
            for (int x = 0; x < gameBoard.GetLength(0); x++)
            {
                Console.Write("|" + GetCellRepresentation(gameBoard[x, y]));
            }
            Console.Write("|");
            Console.WriteLine();
        }
    }

    private static string GetCellRepresentation(ECellState cellValue) =>
    
         cellValue switch
        {
            ECellState.Empty => "   ",
            ECellState.R => $"{Red} o {Reset}",
            ECellState.RWIN => "RRR",
            ECellState.Y => $"{Yellow} o {Reset}",
            ECellState.YWIN => "YYY",
            _ => " ? "
        };
    
    public static void ShowNextPlayer(bool isNextPlayer) 
        => Console.WriteLine("Next Player: " + (isNextPlayer ? $"{Red}Red{Reset}" : $"{Yellow}Yellow{Reset}"));

    public static void WriteError()
    {
        Console.WriteLine("Error");
    }

    private static string GetNumberRepresentation(int number)
    {
        return " " + (number < 10 ? "0" + number : number.ToString());
    }

    public static void WriteWinner(ECellState value)
    {
        Console.WriteLine("Winner: " + (value == ECellState.RWIN ? "R" : "Y"));
    }
    
}