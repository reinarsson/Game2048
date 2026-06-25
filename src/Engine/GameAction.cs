namespace Engine;

public static class GameAction
{
    private const int LowTileValue = 2;
    private const int HighTileValue = 4;
    private const double LowTileSpawnProbability = 0.75;
    private const double RowSpawnProbability = 0.5;

    public static Board Move(Board board, Direction direction) => Move(board, direction, out _);

    public static Board Move(Board board, Direction direction, out int scoreGain)
    {
        Board transformedBoard = Normalize(board, direction);

        scoreGain = MergeBoard(transformedBoard);

        return Denormalize(transformedBoard, direction);
    }

    public static Board SpawnInitialize()
    {
        var populated = new bool[Board.Size];
        for (int i = 0; i < Board.Size; i++)
        {
            populated[i] = Random.Shared.NextDouble() < RowSpawnProbability;
        }

        if (!populated.Any(p => p))
        {
            populated[Random.Shared.Next(Board.Size)] = true;
        }

        List<List<int?>> matrix = [];
        for (int i = 0; i < Board.Size; i++)
        {
            matrix.Add(populated[i] ? RandomizeRow() : EmptyRow());
        }

        return new(matrix);
    }

    public static void SpawnMove(Board board)
    {
        var emptyCells = board.EmptyCells();
        var (row, col) = emptyCells[Random.Shared.Next(emptyCells.Count)];

        board[row, col] = Random.Shared.NextDouble() < LowTileSpawnProbability ? LowTileValue : HighTileValue;
    }

    private static List<int?> RandomizeRow()
    {
        var indices = Enumerable.Range(0, Board.Size).ToArray();
        Random.Shared.Shuffle(indices);

        int?[] row = new int?[Board.Size];
        foreach (int index in indices.Take(Board.Size / 2))
        {
            row[index] = LowTileValue;
        }
        return [.. row];
    }

    private static List<int?> EmptyRow() => [.. new int?[Board.Size]];

    private static Board Normalize(Board board, Direction direction) => direction switch
    {
        Direction.Up => Transpose(board),
        Direction.Down => ReverseRows(Transpose(board)),
        Direction.Right => ReverseRows(board),
        _ => Clone(board),
    };

    private static Board Denormalize(Board transformedBoard, Direction direction) => direction switch
    {
        Direction.Up => Transpose(transformedBoard),
        Direction.Down => Transpose(ReverseRows(transformedBoard)),
        Direction.Right => ReverseRows(transformedBoard),
        _ => transformedBoard,
    };

    private static Board Clone(Board board)
    {
        List<List<int?>> newMatrix = new(Board.Size);
        foreach (var row in board.Matrix)
        {
            newMatrix.Add([.. row]);
        }
        return new Board(newMatrix);
    }

    private static Board ReverseRows(Board board)
    {
        List<List<int?>> newMatrix = new(Board.Size);
        foreach(var row in board.Matrix)
        {
            var reverseRow = row.AsEnumerable().Reverse().ToList();
            newMatrix.Add(reverseRow);
        }
        return new Board(newMatrix);
    }

    private static Board Transpose(Board board)
    {
        List<List<int?>> newMatrix = new(Board.Size);
        for(int col = 0; col < Board.Size; col++)
        {
            List<int?> newRow = new(Board.Size);
            for(int row = 0; row < Board.Size; row++)
            {
                newRow.Add(board[row, col]);
            }
            newMatrix.Add(newRow);
        }
        return new Board(newMatrix);
    }

    private static int MergeList(List<int?> values)
    {
        var count = values.Count;
        var scoreGain = 0;
        for(int i = 0; i < values.Count - 1; i++)
        {
            if (values[i] == values[i + 1])
            {
                values[i] += values[i + 1];
                scoreGain += values[i]!.Value;
                values.RemoveAt(i + 1);
            }
        }
        values.AddRange(Enumerable.Repeat((int?)null, count - values.Count));
        return scoreGain;
    }

    private static int MergeBoard(Board board)
    {
        var scoreGain = 0;
        foreach (var row in board.Matrix)
        {
            var values = row.Where(value => value != null).ToList();

            if (values.Count == 0)
            {
                continue;
            }

            scoreGain += MergeList(values);

            for (int i = 0; i < Board.Size; i++)
            {
                row[i] = values.ElementAtOrDefault(i);
            }
        }
        return scoreGain;
    }
}