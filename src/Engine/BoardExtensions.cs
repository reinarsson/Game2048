namespace Engine;

public static class BoardExtensions
{
    public static Board WithTile(this Board board, int row, int col, int value)
    {
        var matrix = board.Matrix.Select(line => (List<int?>)[.. line]).ToList();
        matrix[row][col] = value;
        return new Board(matrix);
    }
}