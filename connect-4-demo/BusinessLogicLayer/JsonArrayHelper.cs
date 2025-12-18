
namespace BusinessLogicLayer;

public static class JsonArrayHelper
{
    public static ECellState[][] ToJaggedArray(ECellState[,] gameBoard)
    {
        int rows = gameBoard.GetLength(0); //x
        int columns = gameBoard.GetLength(1);// y
        var jaggedArray = new ECellState[rows][];
        
        for (int i = 0; i < rows; i++)
        {
            jaggedArray[i] = new ECellState[columns];
            for (int j = 0; j < columns; j++)
            {
                jaggedArray[i][j] = gameBoard[i, j];
            }
        }
        return jaggedArray;
    }

    public static ECellState[,] ToGameboard(ECellState[][] jaggedArray)
    {
        if (jaggedArray.Length == 0)
            return new ECellState[0, 0];
        int rows = jaggedArray.Length;
        int columns = jaggedArray[0].Length;
        ECellState[,] gameBoard = new ECellState[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                gameBoard[i, j] = jaggedArray[i][j];
            }
        }
        return gameBoard;
    }
    

    public static ECellState[,] GetEmptyBoard(GameConfig gameConfig)
    {
        ECellState[,] gameBoard = new ECellState[gameConfig.BoardWidth, gameConfig.BoardHeight];
        for (int i = 0; i < gameConfig.BoardWidth; i++)
        {
            for (int j = 0; j < gameConfig.BoardHeight; j++)
            {
                gameBoard[i, j] = ECellState.Empty;
            }
        }
        return gameBoard;
    }

}