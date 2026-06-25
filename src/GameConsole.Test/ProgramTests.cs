using Engine;

namespace GameConsole.Test;

public class ProgramTests
{
    [Theory]
    [InlineData(ConsoleKey.UpArrow, Direction.Up)]
    [InlineData(ConsoleKey.W, Direction.Up)]
    [InlineData(ConsoleKey.DownArrow, Direction.Down)]
    [InlineData(ConsoleKey.S, Direction.Down)]
    [InlineData(ConsoleKey.LeftArrow, Direction.Left)]
    [InlineData(ConsoleKey.A, Direction.Left)]
    [InlineData(ConsoleKey.RightArrow, Direction.Right)]
    [InlineData(ConsoleKey.D, Direction.Right)]
    public void MapToDirection_MapsRecognizedKeys(ConsoleKey key, Direction expected)
    {
        Assert.Equal(expected, Program.MapToDirection(key));
    }

    [Theory]
    [InlineData(ConsoleKey.Q)]
    [InlineData(ConsoleKey.Escape)]
    [InlineData(ConsoleKey.Spacebar)]
    public void MapToDirection_ReturnsNull_ForNonMovementKeys(ConsoleKey key)
    {
        Assert.Null(Program.MapToDirection(key));
    }

    [Theory]
    [InlineData(ConsoleKey.Q, true)]
    [InlineData(ConsoleKey.Escape, true)]
    [InlineData(ConsoleKey.UpArrow, false)]
    [InlineData(ConsoleKey.Spacebar, false)]
    public void IsQuitKey_RecognizesQuitKeysOnly(ConsoleKey key, bool expected)
    {
        Assert.Equal(expected, Program.IsQuitKey(key));
    }

    [Theory]
    [InlineData(ConsoleKey.H, true)]
    [InlineData(ConsoleKey.Q, false)]
    [InlineData(ConsoleKey.UpArrow, false)]
    public void IsHintKey_RecognizesHKeyOnly(ConsoleKey key, bool expected)
    {
        Assert.Equal(expected, Program.IsHintKey(key));
    }

    [Fact]
    public void FormatBoard_RendersGridWithDashesForEmptyCells()
    {
        Board board = new([
            [null, 8, 2, 2],
            [4, 2, null, 2],
            [null, null, null, null],
            [null, null, null, 2],
        ]);

        var expected = string.Join(Environment.NewLine,
            "   - |    8 |    2 |    2",
            "   4 |    2 |    - |    2",
            "   - |    - |    - |    -",
            "   - |    - |    - |    2");

        Assert.Equal(expected, Program.FormatBoard(board));
    }
}
