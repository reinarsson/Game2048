namespace Engine.Test;

public class BoardTests
{
    [Fact]
    public void Constructor_CreatesEmptyBoard()
    {
        Board board = new();

        Assert.Equal(Board.Size, board.Matrix.Count);
        Assert.All(board.Matrix, row => Assert.Equal(Board.Size, row.Count));
        Assert.All(board.Matrix.SelectMany(row => row), value => Assert.Null(value));
    }

    [Fact]
    public void EmptyCells_ReturnsCoordinatesOfEveryNullCell()
    {
        Board board = new([
            [2, null, 2, null],
            [null, null, null, null],
            [2, 2, 2, 2],
            [null, 2, null, 2],
        ]);

        var emptyCells = board.EmptyCells();

        Assert.Equal(8, emptyCells.Count);
        Assert.All(emptyCells, cell => Assert.Null(board[cell.Row, cell.Col]));
    }

    [Fact]
    public void EmptyCells_ReturnsEmpty_WhenBoardIsFull()
    {
        var board = TestFixtures.GetBoard("no_more_moves");

        Assert.Empty(board.EmptyCells());
    }

    [Fact]
    public void Evaluate_ReturnsLost_WhenNoMovesRemain()
    {
        var board = TestFixtures.GetBoard("no_more_moves");

        Assert.Equal(GameStatus.Lost, board.Evaluate());
    }

    [Fact]
    public void Evaluate_ReturnsWon_WhenTileReaches2048()
    {
        var board = TestFixtures.GetBoard("win_condition");

        Assert.Equal(GameStatus.Won, board.Evaluate());
    }

    [Fact]
    public void Evaluate_ReturnsInProgress_WhenMovesRemain()
    {
        var board = TestFixtures.GetBoard("move_left_before");

        Assert.Equal(GameStatus.InProgress, board.Evaluate());
    }
}
