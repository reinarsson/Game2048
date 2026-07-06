using Engine;

namespace Advisor.Test;

public class ExpectimaxMoveAdvisorTests
{
    private readonly ExpectimaxMoveAdvisor _advisor = new();

    [Fact]
    public void SuggestMove_ReturnsNull_WhenGameIsWon()
    {
        Board board = new([
            [2, 4, 2, 4],
            [4, 2, 4, 2],
            [2, 4, 2048, 4],
            [4, 2, 4, 2],
        ]);

        Assert.Null(_advisor.SuggestMove(board));
    }

    [Fact]
    public void SuggestMove_ReturnsNull_WhenGameIsLost()
    {
        Board board = new([
            [2, 4, 2, 4],
            [4, 2, 4, 2],
            [2, 4, 2, 4],
            [4, 2, 4, 2],
        ]);

        Assert.Null(_advisor.SuggestMove(board));
    }

    [Fact]
    public void SuggestMove_ReturnsAValidMove()
    {
        Board board = new([
            [null, 8, 2, 2],
            [4, 2, null, 2],
            [null, null, null, null],
            [null, null, null, 2],
        ]);

        var direction = _advisor.SuggestMove(board);

        Assert.NotNull(direction);
        var result = GameAction.Move(board, direction.Value);
        Assert.False(result.HasSameValues(board));
    }

    [Fact]
    public void SuggestMove_NeverSuggestsANoOpMove()
    {
        // Left and Up are no-ops on this board (tiles already pushed left and up).
        // Right and Down are the only valid moves.
        Board board = new([
            [2, 4, null, null],
            [null, null, null, null],
            [null, null, null, null],
            [null, null, null, null],
        ]);

        var direction = _advisor.SuggestMove(board);

        Assert.NotNull(direction);
        var result = GameAction.Move(board, direction.Value);
        Assert.False(result.HasSameValues(board));
    }

    [Fact]
    public void SuggestMove_SuggestsWinningMove_WhenOneMoveAwayFrom2048()
    {
        Board board = new([
            [1024, 1024, null, null],
            [null, null, null, null],
            [null, null, null, null],
            [null, null, null, null],
        ]);

        var direction = _advisor.SuggestMove(board);

        Assert.True(direction == Direction.Left || direction == Direction.Right);
    }

    [Fact]
    public void SuggestMove_PrefersTheMergeOverNonMergingMoves()
    {
        Board board = new([
            [2, 2, null, null],
            [null, null, null, null],
            [null, null, null, null],
            [null, null, null, null],
        ]);

        var direction = _advisor.SuggestMove(board);

        Assert.True(direction == Direction.Left || direction == Direction.Right);
    }

    [Theory]
    [InlineData(5.0, 10, 4.0, 999, true)]   // higher heuristic value always wins, regardless of score gain
    [InlineData(4.0, 10, 5.0, 1, false)]    // lower heuristic value always loses, regardless of score gain
    [InlineData(5.0, 10, 5.0, 5, true)]     // tied heuristic value: higher score gain wins the tiebreak
    [InlineData(5.0, 5, 5.0, 10, false)]    // tied heuristic value: lower score gain loses the tiebreak
    [InlineData(5.0, 5, 5.0, 5, false)]     // fully tied: not strictly better, keep the existing best
    public void IsBetterCandidate_BreaksHeuristicTiesByScoreGain(
        double value, int scoreGain, double bestValue, int bestScoreGain, bool expected)
    {
        Assert.Equal(expected, ExpectimaxMoveAdvisor.IsBetterCandidate(value, scoreGain, bestValue, bestScoreGain));
    }
}
