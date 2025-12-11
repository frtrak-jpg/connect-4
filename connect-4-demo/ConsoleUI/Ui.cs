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

    static int selectedRow = 5;
    
    public static void DrawBoard(ECellState[,] gameBoard, int? selectedRow,
    int? selectedCol)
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

                Console.Write("|");
                var cellValue = gameBoard[x, y];
                if (cellValue == ECellState.R){Console.ForegroundColor = ConsoleColor.Red;}
                else if (cellValue == ECellState.Y){Console.ForegroundColor = ConsoleColor.Yellow;}

                bool isSelected = x == selectedRow && y == selectedCol;
                
                if (isSelected)
                {
                    ColorSelectedCell();
                }
                
                Console.Write(GetCellRepresentation(cellValue));
                Console.ResetColor();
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
            ECellState.R => " o ",
            ECellState.RWIN => " o ",
            ECellState.Y => " o ",
            ECellState.YWIN => " o ",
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

    public static void ColorSelectedCell()
    {
        Console.BackgroundColor = ConsoleColor.White;
    }
    
}