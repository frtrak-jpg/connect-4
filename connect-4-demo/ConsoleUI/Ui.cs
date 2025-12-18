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

    public static void DisplayMoveCount(List <ECellState[][]> boardSnapshots)
    {
        Console.WriteLine(boardSnapshots.Count);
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

    public static void WriteWinner(ECellState value)
    {
        Console.WriteLine("CONGRATULATIONS! WINNER IS: " + (value == ECellState.RWIN ? $"{Red}Red{Reset}" : 
            $"{Yellow}Yellow{Reset}"));
    }
    
    public static bool MarkWinningLine(ECellState[,] board, int winN = 4)
{
    int width  = board.GetLength(0);
    int height = board.GetLength(1);

    // 4 направления: →, ↓, ↘, ↗
    (int dx, int dy)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            var cell = Normalize(board[x, y]);
            if (cell != ECellState.R && cell != ECellState.Y) continue;

            foreach (var (dx, dy) in dirs)
            {
                if (!HasWinFrom(board, x, y, dx, dy, cell, winN)) continue;

                // Найдём "самое раннее" начало линии, чтобы корректно выделить ровно winN подряд
                int sx = x, sy = y;
                while (InBounds(sx - dx, sy - dy, width, height) &&
                       Normalize(board[sx - dx, sy - dy]) == cell)
                {
                    sx -= dx;
                    sy -= dy;
                }

                // Помечаем ровно winN клеток
                for (int i = 0; i < winN; i++)
                {
                    int px = sx + dx * i;
                    int py = sy + dy * i;

                    board[px, py] = cell == ECellState.R ? ECellState.RWIN : ECellState.YWIN;
                }

                return true;
            }
        }
    }

    return false;
}

private static bool HasWinFrom(ECellState[,] board, int x, int y, int dx, int dy, ECellState who, int winN)
{
    int width  = board.GetLength(0);
    int height = board.GetLength(1);

    for (int i = 0; i < winN; i++)
    {
        int px = x + dx * i;
        int py = y + dy * i;

        if (!InBounds(px, py, width, height)) return false;
        if (Normalize(board[px, py]) != who) return false;
    }
    return true;
}

private static bool InBounds(int x, int y, int width, int height)
    => x >= 0 && x < width && y >= 0 && y < height;

// Чтобы WIN-состояния считались тем же цветом при проверке
private static ECellState Normalize(ECellState c) => c switch
{
    ECellState.RWIN => ECellState.R,
    ECellState.YWIN => ECellState.Y,
    _ => c
};

    
    //public static string 
    
    
}