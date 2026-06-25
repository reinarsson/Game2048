using Engine;

namespace Advisor;

public sealed class ExpectimaxMoveAdvisor : IMoveAdvisor
{
    private const int DefaultDepth = 3;

    private const double EmptyCellWeight = 2.7;
    private const double MonotonicityWeight = 1.0;
    private const double SmoothnessWeight = 0.1;
    private const double MaxTileWeight = 1.0;

    public Direction? SuggestMove(Board board) => SuggestMove(board, DefaultDepth);

    public Direction? SuggestMove(Board board, int depth)
    {
        if (board.Evaluate() != GameStatus.InProgress)
        {
            return null;
        }

        Direction? bestDirection = null;
        var bestValue = double.NegativeInfinity;
        var bestScoreGain = int.MinValue;

        foreach (var (direction, next, scoreGain) in ValidMoves(board))
        {
            var value = Expectimax(next, depth - 1, isPlayerTurn: false);
            if (IsBetterCandidate(value, scoreGain, bestValue, bestScoreGain))
            {
                bestValue = value;
                bestScoreGain = scoreGain;
                bestDirection = direction;
            }
        }

        return bestDirection;
    }

    internal static bool IsBetterCandidate(double value, int scoreGain, double bestValue, int bestScoreGain) =>
        value > bestValue || (value == bestValue && scoreGain > bestScoreGain);

    private static double Expectimax(Board board, int depth, bool isPlayerTurn)
    {
        if (depth <= 0 || board.Evaluate() != GameStatus.InProgress)
        {
            return HeuristicScore(board);
        }

        return isPlayerTurn ? ExpectimaxPlayerTurn(board, depth) : ExpectimaxChanceTurn(board, depth);
    }

    private static double ExpectimaxPlayerTurn(Board board, int depth)
    {
        var best = double.NegativeInfinity;

        foreach (var (_, next, _) in ValidMoves(board))
        {
            best = Math.Max(best, Expectimax(next, depth - 1, isPlayerTurn: false));
        }

        return best;
    }

    private static double ExpectimaxChanceTurn(Board board, int depth)
    {
        var emptyCells = board.EmptyCells();

        var total = 0.0;
        foreach (var (row, col) in emptyCells)
        {
            total += 0.75 * Expectimax(WithTile(board, row, col, 2), depth - 1, isPlayerTurn: true);
            total += 0.25 * Expectimax(WithTile(board, row, col, 4), depth - 1, isPlayerTurn: true);
        }

        return total / emptyCells.Count;
    }

    private static IEnumerable<(Direction Direction, Board Board, int ScoreGain)> ValidMoves(Board board)
    {
        foreach (var direction in Enum.GetValues<Direction>())
        {
            var next = GameAction.Move(board, direction, out var scoreGain);
            if (!next.HasSameValues(board))
            {
                yield return (direction, next, scoreGain);
            }
        }
    }

    private static Board WithTile(Board board, int row, int col, int value)
    {
        var matrix = board.Matrix.Select(line => (List<int?>)[.. line]).ToList();
        matrix[row][col] = value;
        return new Board(matrix);
    }

    private static double HeuristicScore(Board board)
    {
        var maxTileValue = MaxTileValue(board);
        var maxTileScore = maxTileValue > 0 ? Math.Log2(maxTileValue) : 0;

        return EmptyCellWeight * board.EmptyCells().Count
             - MonotonicityWeight * MonotonicityPenalty(board)
             - SmoothnessWeight * SmoothnessPenalty(board)
             + MaxTileWeight * maxTileScore;
    }

    private static int MaxTileValue(Board board) =>
        board.Matrix.SelectMany(row => row).Where(value => value != null).Select(value => value!.Value).DefaultIfEmpty(0).Max();

    private static double MonotonicityPenalty(Board board)
    {
        var penalty = 0.0;

        foreach (var row in board.Matrix)
        {
            penalty += LineMonotonicityPenalty(row);
        }

        for (var col = 0; col < Board.Size; col++)
        {
            var column = Enumerable.Range(0, Board.Size).Select(row => board[row, col]).ToList();
            penalty += LineMonotonicityPenalty(column);
        }

        return penalty;
    }

    private static double LineMonotonicityPenalty(List<int?> line)
    {
        var values = line.Where(value => value != null).Select(value => Math.Log2(value!.Value)).ToList();

        var increasingPenalty = 0.0;
        var decreasingPenalty = 0.0;

        for (var i = 0; i < values.Count - 1; i++)
        {
            var diff = values[i + 1] - values[i];
            if (diff < 0)
            {
                increasingPenalty += -diff;
            }
            else
            {
                decreasingPenalty += diff;
            }
        }

        return Math.Min(increasingPenalty, decreasingPenalty);
    }

    private static double SmoothnessPenalty(Board board)
    {
        var penalty = 0.0;

        for (var row = 0; row < Board.Size; row++)
        {
            for (var col = 0; col < Board.Size; col++)
            {
                var value = board[row, col];
                if (value == null)
                {
                    continue;
                }

                var logValue = Math.Log2(value.Value);

                if (col + 1 < Board.Size && board[row, col + 1] != null)
                {
                    penalty += Math.Abs(logValue - Math.Log2(board[row, col + 1]!.Value));
                }

                if (row + 1 < Board.Size && board[row + 1, col] != null)
                {
                    penalty += Math.Abs(logValue - Math.Log2(board[row + 1, col]!.Value));
                }
            }
        }

        return penalty;
    }
}
