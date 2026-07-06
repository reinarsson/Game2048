namespace Engine.Test;

public class GameTests
{
    [Fact]
    public void Constructor_InitializesBoardWithOnlyTwosAndNulls_AndInProgressStatus()
    {
        Game game = new();

        var values = game.Board.Matrix.SelectMany(row => row).ToList();
        Assert.All(values, v => Assert.True(v is null or 2));
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Fact]
    public void Constructor_WithBoard_EvaluatesInitialStatus()
    {
        Game game = new(TestFixtures.GetBoard("win_condition"));

        Assert.Equal(GameStatus.Won, game.Status);
    }

    [Fact]
    public void Move_MergesAndSpawnsExactlyOneNewTile()
    {
        Game game = new(TestFixtures.GetBoard("move_left_before"));

        game.Move(Direction.Left);

        var expected = TestFixtures.GetBoard("move_left_after");
        for (int row = 0; row < Board.Size; row++)
        {
            for (int col = 0; col < Board.Size; col++)
            {
                if (expected[row, col] != null)
                {
                    Assert.Equal(expected[row, col], game.Board[row, col]);
                }
            }
        }

        var expectedCount = expected.Matrix.SelectMany(row => row).Count(v => v != null);
        var actualCount = game.Board.Matrix.SelectMany(row => row).Count(v => v != null);
        Assert.Equal(expectedCount + 1, actualCount);
    }

    [Fact]
    public void Move_DoesNotSpawn_WhenBoardIsUnchanged()
    {
        var board = TestFixtures.GetBoard("no_more_moves");
        Game game = new(board);
        var tileCountBefore = board.Matrix.SelectMany(row => row).Count(v => v != null);

        game.Move(Direction.Left);

        var tileCountAfter = game.Board.Matrix.SelectMany(row => row).Count(v => v != null);
        Assert.Equal(tileCountBefore, tileCountAfter);
    }

    [Fact]
    public void Move_SetsStatusToLost_WhenNoMovesRemain()
    {
        Game game = new(TestFixtures.GetBoard("no_more_moves"));

        game.Move(Direction.Left);

        Assert.Equal(GameStatus.Lost, game.Status);
    }

    [Fact]
    public void Move_SetsStatusToWon_WhenTileReaches2048()
    {
        Game game = new(TestFixtures.GetBoard("one_move_from_win"));

        game.Move(Direction.Left);

        Assert.Equal(GameStatus.Won, game.Status);
    }
}
