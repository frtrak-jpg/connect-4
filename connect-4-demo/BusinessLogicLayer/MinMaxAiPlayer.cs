namespace BusinessLogicLayer;

public class MinMaxAiPlayer : AiPlayer
{
    
    public int ChooseMove(ECellState[,] boardSnapshot, bool nextMoveByRed, GameConfig config)
    {
        var myCell = nextMoveByRed ? ECellState.R : ECellState.Y;
        var opponent = nextMoveByRed ? ECellState.Y : ECellState.R;

        var validColumns = GetValidColumns(boardSnapshot);
        if (validColumns.Count == 0) throw new InvalidOperationException("No legal moves");

        int bestScore = int.MinValue;
        List<int> bestMoves = new();
        var rnd = new Random();

        foreach (int x in validColumns)
        {
            var copy = (ECellState[,])boardSnapshot.Clone();

            int y = FindDropRow(copy, x);
            if (y == -1) continue;

            copy[x, y] = myCell;

            int score = Minimax(copy, depth: 4 - 1, maximizingPlayer: false, myCell, opponent,
                alpha: int.MinValue, beta: int.MaxValue, config);

            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add(x);
            }
            else if (score == bestScore)
            {
                bestMoves.Add(x);
            }
        }

        return bestMoves[rnd.Next(bestMoves.Count)];
    }

    // ---------- Minimax ----------

    private int Minimax(ECellState[,] board, int depth, bool maximizingPlayer,
        ECellState myCell, ECellState opponent, int alpha, int beta, GameConfig config)
    {
        if (depth == 0 || IsTerminal(board, myCell, opponent, config))
            return EvaluateBoard(board, myCell, opponent, config);

        var validColumns = GetValidColumns(board);

        if (maximizingPlayer)
        {
            int maxEval = int.MinValue;

            foreach (int x in validColumns)
            {
                var copy = (ECellState[,])board.Clone();
                int y = FindDropRow(copy, x);
                if (y == -1) continue;

                copy[x, y] = myCell;

                int eval = Minimax(copy, depth - 1, false, myCell, opponent, alpha, beta, config);

                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha) break;
            }

            return maxEval;
        }
        else
        {
            int minEval = int.MaxValue;

            foreach (int x in validColumns)
            {
                var copy = (ECellState[,])board.Clone();
                int y = FindDropRow(copy, x);
                if (y == -1) continue;

                copy[x, y] = opponent;

                int eval = Minimax(copy, depth - 1, true, myCell, opponent, alpha, beta, config);

                minEval = Math.Min(minEval, eval);
                beta = Math.Min(beta, eval);
                if (beta <= alpha) break;
            }

            return minEval;
        }
    }

    // ---------- Terminal / Win check (wrap-around X) ----------

    private bool IsTerminal(ECellState[,] board, ECellState myCell, ECellState opponent, GameConfig config)
        => HasConnect(board, myCell, config) || HasConnect(board, opponent, config) || GetValidColumns(board).Count == 0;

    private bool HasConnect(ECellState[,] board, ECellState cell, GameConfig config)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);
        int win = config.WinCondition;

        (int dx, int dy)[] dirs = { (1, 0), (0, 1), (1, 1), (1, -1) };

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            if (board[x, y] != cell) continue;

            foreach (var (dx, dy) in dirs)
            {
                int count = 1;
                int nx = x + dx;
                int ny = y + dy;

                while (count < win)
                {
                    if (nx < 0) nx += width;
                    if (nx >= width) nx -= width;

                    if (ny < 0 || ny >= height) break;
                    if (board[nx, ny] != cell) break;

                    count++;
                    nx += dx;
                    ny += dy;
                }

                if (count >= win) return true;
            }
        }

        return false;
    }

    // ---------- Evaluation ----------

    private int EvaluateBoard(ECellState[,] board, ECellState myCell, ECellState opponent, GameConfig config)
    {
        if (HasConnect(board, myCell, config)) return 100_000;
        if (HasConnect(board, opponent, config)) return -100_000;

        int score = 0;
        int width = board.GetLength(0);
        int height = board.GetLength(1);

        int center = width / 2;
        for (int y = 0; y < height; y++)
        {
            if (board[center, y] == myCell) score += 3;
            if (board[center, y] == opponent) score -= 3;
        }

        return score;
    }

    // ---------- Helpers ----------

    private List<int> GetValidColumns(ECellState[,] board)
    {
        int width = board.GetLength(0);
        var result = new List<int>();

        for (int x = 0; x < width; x++)
            if (board[x, 0] == ECellState.Empty)
                result.Add(x);

        return result;
    }

    private int FindDropRow(ECellState[,] board, int x)
    {
        int height = board.GetLength(1);
        for (int y = height - 1; y >= 0; y--)
            if (board[x, y] == ECellState.Empty)
                return y;
        return -1;
    }
}
