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
        
        BuildNumbers(gameBoard.GetLength(0));
        
        for (int y = 0; y < gameBoard.GetLength(1); y++)
        {
            
            for (int x = 0; x < gameBoard.GetLength(0); x++)
            {
                if (x == 0)
                {
                    Console.Write("   +---+");
                }
                else{Console.Write("---+");}
            }
            Console.Write("   ");
            
            Console.WriteLine();
            Console.Write("<- ");
            for (int x = 0; x < gameBoard.GetLength(0); x++)
            {
                Console.Write("|" + GetCellRepresentation(gameBoard[x, y]));
            }
            Console.Write("|");
            Console.Write(" ->");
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
    
    private static string BuildSeparator(int width)
    {
        string result = "   +";
        for (int i = 0; i < width; i++)
        {
            result += "---+";
        }
        return result + "   ";
    }
    // private static string BuildCells(int width)
    // {
    //     string result = "<- ";
    //     for (int x = 0; x < width; x++)
    //     {
    //         result =
    //         Console.Write("|" + GetCellRepresentation(gameBoard[x, y]));
    //     }
    //     return result + "| ->";
    // }   
    private static void BuildNumbers(int width)
    {
        string result = "   ";
        for (int x = 0; x < width; x++)
        {
            result += "|" + GetNumberRepresentation(x + 1);
        }
        //return result + "|  ";
        Console.WriteLine(result + "|  "); 
    }   
    
    public static void ShowNextPlayer(bool isNextPlayer) 
        => Console.WriteLine("Next Player: " + (isNextPlayer ? $"{Red}Red{Reset}" : $"{Yellow}Yellow{Reset}"));
    private static string GetNumberRepresentation(int number)
    {
        return " " + (number < 10 ? "0" + number : number.ToString());
    }

    public static void WriteWinner(ECellState value)
    {
        Console.WriteLine("Winner: " + (value == ECellState.RWIN ? "R" : "Y"));
    }
    
    public static void Pause(string message = "\nPress any key to continue...")
    {
        Console.WriteLine(message);
        Console.ReadKey(true);
    }
    
}