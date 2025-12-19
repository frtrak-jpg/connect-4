using System;
using System.Text;
using BusinessLogicLayer;
using MenuSystem;


namespace ConsoleUI;

public static class Ui
{
    //TODO:make configurations be able to choose colours
    public const string Red    = "\x1b[31m";
    public const string Yellow = "\x1b[33m";
    public const string Reset  = "\x1b[0m";
    
    public static void DrawBoard(ECellState[,] gameBoard, int? selectedColumn, bool? moveByRed)
    {
        int width = gameBoard.GetLength(0);

        if (moveByRed.HasValue && selectedColumn.HasValue)
        {
            DrawChip(width, moveByRed.Value ? ECellState.R : ECellState.Y, selectedColumn.Value);
        }
        
        for (int y = 0; y < gameBoard.GetLength(1); y++)
        {
            
            for (int x = 0; x < width; x++)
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
            for (int x = 0; x < width; x++)
            {

                Console.Write("|");
                var cellValue = gameBoard[x, y];
                if (cellValue == ECellState.R){Console.ForegroundColor = ConsoleColor.Red;}
                else if (cellValue == ECellState.Y){Console.ForegroundColor = ConsoleColor.Yellow;}
                
                
                
                Console.Write(GetCellRepresentation(cellValue));
                Console.ResetColor();
            }
            Console.Write("|");
            Console.Write(" ->");
            Console.WriteLine();
        }
    }

    public static void DisplayMoveCount(List<ECellState[][]> boardSnapshots)
    {
        Console.WriteLine($"Move Count: {boardSnapshots.Count - 1}");
}

    private static string GetCellRepresentation(ECellState cellValue) =>
    
         cellValue switch
        {
            ECellState.Empty => "   ",
            ECellState.R => $"{Red} o {Reset}",
            ECellState.RWIN => " o ",
            ECellState.Y => $"{Yellow} o {Reset}",
            ECellState.YWIN => " o ",
            _ => " ? "
        };

    public static string GetPlayerStringRepresentation(EPlayerType playerType)
    => playerType switch
        {
            EPlayerType.Ai => "Ai",
            EPlayerType.Human => "Human",
            _ => "?"
    };

    public static string GetVersusString(EPlayerType p1, EPlayerType p2) =>
        $"{GetPlayerStringRepresentation(p1)} vs {GetPlayerStringRepresentation(p2)}";
    
    private static void SetCursor(int height)
    {

        int consoleWidth = Console.WindowWidth;
        int consoleHeight = Console.WindowHeight;

        int boardHeight = height + 1;
        int topPadding = (consoleHeight - boardHeight) / 2;
        
        Console.SetCursorPosition(0, topPadding);
        
        
    }
    
    private static void WriteCentered(string text, int consoleWidth)
    {
        int leftPadding = (consoleWidth - text.Length) / 2;
        if (leftPadding < 0) leftPadding = 0;

        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.WriteLine(text);
    }
    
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
    
    private static void DrawChip(int width, ECellState cellValue, int? column)
    {
        string result = "   ";
        for (int x = 0; x < width; x++)
        {
            result += "|";
            result += (x == column) ? GetCellRepresentation(cellValue)
                : GetCellRepresentation(ECellState.Empty);
        }
        //return result + "|  ";
        Console.WriteLine(result + "|  "); 
    }   
    
    public static void ShowNextPlayer(bool isNextPlayer) 
        => Console.WriteLine("Next Player: " + (isNextPlayer ? $"{Red}Red{Reset}" : $"{Yellow}Yellow{Reset}"));

    private static string GetNumberRepresentation(int number)
    {
        return $" {number} ";
    }

    public static void WriteWinner(ECellState cellValue)
    {
        if (cellValue == ECellState.DRAW)
        {
            Console.WriteLine("It's a DRAW!");
        }
        else
        {
            Console.WriteLine("CONGRATULATIONS! WINNER IS: " + (cellValue == ECellState.RWIN ? $"{Red}Red{Reset}" : 
                $"{Yellow}Yellow{Reset}"));   
        }
    }

    public static void ImitateSavingScreen()
    {
        Console.WriteLine("Saved the game!");
        Console.WriteLine("Loading...");
        Thread.Sleep(1500);
    }

    public static MenuResult? NameYourGame()
    {
        Console.Clear();
        Console.WriteLine("Name your game. Leave empty for default");
        var userInput = Console.ReadLine();
        return string.IsNullOrEmpty(userInput)
        ? new MenuResult(EMenuAction.Select)
        : new MenuResult(EMenuAction.Select, userInput);
    }
    

    
    
}