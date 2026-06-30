namespace Engine.Test;

public class GameActionTests
{
    [Theory]
    [InlineData(Direction.Left, "move_left_before", "move_left_after")]
    [InlineData(Direction.Right, "move_right_before", "move_right_after")]
    [InlineData(Direction.Up, "move_up_before", "move_up_after")]
    [InlineData(Direction.Down, "move_down_before", "move_down_after")]
    public void Move_SlidesAndMergesTiles(Direction direction, string beforeKey, string afterKey)
    {
        var before = TestFixtures.GetBoard(beforeKey);
        var expected = TestFixtures.GetBoard(afterKey);

        var result = GameAction.Move(before, direction);

        Assert.Equal(expected.Matrix, result.Matrix);
    }

    [Fact]
    public void Move_ReportsScoreGain_AsSumOfMergedValues()
    {
        var before = TestFixtures.GetBoard("move_left_before");

        GameAction.Move(before, Direction.Left, out var scoreGain);

        // Two merges happen: 2+2->4 in row 0, and 2+2->4 in row 1.
        Assert.Equal(8, scoreGain);
    }

    [Fact]
    public void SpawnInitialize_EachRowHasEitherZeroOrTwoTwos()
    {
        var board = GameAction.SpawnInitialize();

        foreach (var row in board.Matrix)
        {
            var twoCount = row.Count(v => v == 2);
            Assert.True(twoCount is 0 or 2, $"Expected 0 or 2 twos, got {twoCount}.");
            Assert.Equal(Board.Size - twoCount, row.Count(v => v == null));
        }
    }

    [Fact]
    public void SpawnInitialize_TotalTwoCountIsAlwaysBetweenTwoAndEight()
    {
        // 200 trials, since the all-rows-empty fallback only triggers ~1/16 of the time
        // and this is the test that exercises it.
        for (var i = 0; i < 200; i++)
        {
            var totalTwos = GameAction.SpawnInitialize().Matrix.SelectMany(row => row).Count(v => v == 2);
            Assert.InRange(totalTwos, 2, 8);
        }
    }

    [Fact]
    public void SpawnInitialize_RowsAreSometimesEmptyAndSometimesPopulated()
    {
        var sawEmptyRow = false;
        var sawPopulatedRow = false;

        for (var i = 0; i < 100; i++)
        {
            foreach (var row in GameAction.SpawnInitialize().Matrix)
            {
                if (row.All(v => v == null))
                {
                    sawEmptyRow = true;
                }
                else
                {
                    sawPopulatedRow = true;
                }
            }
        }

        Assert.True(sawEmptyRow, "Expected at least one empty row across 100 initial boards.");
        Assert.True(sawPopulatedRow, "Expected at least one populated row across 100 initial boards.");
    }

    [Fact]
    public void SpawnMove_AddsExactlyOneTileWithValueTwoOrFour()
    {
        // Only one empty cell, so which cell gets the new tile is deterministic.
        Board board = new([
            [2, 2, 2, 2],
            [2, 2, 2, 2],
            [2, 2, 2, 2],
            [2, 2, 2, null],
        ]);
        var (row, col) = Assert.Single(board.EmptyCells());

        var result = GameAction.SpawnMove(board);

        Assert.True(result[row, col] == 2 || result[row, col] == 4);
    }

    [Fact]
    public void SpawnMove_ThrowsImmediately_WhenBoardIsFull()
    {
        var board = TestFixtures.GetBoard("no_more_moves");

        Assert.ThrowsAny<ArgumentException>(() => GameAction.SpawnMove(board));
    }

    [Theory]
    [InlineData(Direction.Left, "move_left_before")]
    [InlineData(Direction.Right, "move_right_before")]
    [InlineData(Direction.Up, "move_up_before")]
    [InlineData(Direction.Down, "move_down_before")]
    public void Move_DoesNotMutateInputBoard(Direction direction, string beforeKey)
    {
        var original = TestFixtures.GetBoard(beforeKey);
        var snapshot = TestFixtures.GetBoard(beforeKey);

        GameAction.Move(original, direction);

        Assert.Equal(snapshot.Matrix, original.Matrix);
    }
}
