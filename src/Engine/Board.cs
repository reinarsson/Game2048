namespace Engine;

public sealed class Board
{
    private const int _size = 4;
    private const int _winValue = 2048;

    public Board() : this(Enumerable.Range(0, Size)
        .Select(_ => Enumerable.Repeat((int?)null, Size).ToList())
        .ToList())
    {
    }

    public Board(List<List<int?>> matrix)
    {
        Matrix = matrix;
    }

    public List<List<int?>> Matrix { get; }

    public int? this[int row, int col]
    {
        get => Matrix[row][col];
        set => Matrix[row][col] = value;
    }

    public static int Size => _size;

    public GameStatus Evaluate()
    {
        var hasEmpty = false;
        var canMerge = false;

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                var value = this[row, col];
                if (value == null)
                {
                    hasEmpty = true;
                    continue;
                }
                if (value >= _winValue)
                {
                    return GameStatus.Won;
                }

                if (col + 1 < Size && this[row, col + 1] == value)
                {
                    canMerge = true;
                }

                if (row + 1 < Size && this[row + 1, col] == value)
                {
                    canMerge = true;
                }
            }
        }

        return (hasEmpty || canMerge) ? GameStatus.InProgress : GameStatus.Lost;
    }

    public List<(int Row, int Col)> EmptyCells()
    {
        List<(int Row, int Col)> cells = new();
        for (var row = 0; row < Size; row++)
        {
            for (var col = 0; col < Size; col++)
            {
                if (this[row, col] == null)
                {
                    cells.Add((row, col));
                }
            }
        }
        return cells;
    }

    public bool HasSameValues(Board other)
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (this[row, col] != other[row, col])
                {
                    return false;
                }
            }
        }
        return true;
    }
}
