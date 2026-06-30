using Engine;

namespace Advisor.Test;

public class ExpectimaxMoveAdvisorIntegrationTests
{
    // ExpectimaxMoveAdvisor's interactive default (depth 3) is tuned for real-time hints and
    // doesn't win reliably; depth 4 trades speed for a meaningfully higher win rate, which this
    // test needs to pass without being flaky.
    private const int SearchDepth = 4;
    private const int GameCount = 10;

    private readonly ExpectimaxMoveAdvisor _advisor = new();

    [Fact(Skip = "Slow: plays 10 full games at search depth 4. Re-enable when verifying advisor performance.")]
    public void SuggestMove_WinsAtLeastOneOfTenGames()
    {
        var wins = 0;

        for (var i = 1; i <= GameCount; i++)
        {
            var status = PlayGame();
            Console.WriteLine($"Game {i}: {status}");

            if (status == GameStatus.Won)
            {
                wins++;
            }
        }

        Assert.True(wins >= 1, $"Expected at least one win across {GameCount} games, got {wins}.");
    }

    private GameStatus PlayGame()
    {
        Game game = new();

        while (game.Status == GameStatus.InProgress)
        {
            var direction = _advisor.SuggestMove(game.Board, SearchDepth);
            if (direction == null)
            {
                break;
            }

            game.Move(direction.Value);
        }

        return game.Status;
    }
}
