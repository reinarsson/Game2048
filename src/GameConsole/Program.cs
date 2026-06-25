using Advisor;
using Engine;

namespace GameConsole;

public static class Program
{
    private const string Instructions = "2048 - arrow keys/WASD to move, H for a hint, Q to quit";
    private const string WinMessage = "You win!";
    private const string LoseMessage = "Game over - no more moves.";
    private const string HintPrefix = "Hint: try ";
    private const string NoHintAvailableMessage = "Hint: no moves available.";

    private static readonly IMoveAdvisor _advisor = new ExpectimaxMoveAdvisor();

    public static void Main()
    {
        Game game = new();

        while (true)
        {
            RenderBoard(game.Board);

            if (game.Status != GameStatus.InProgress)
            {
                Console.WriteLine(game.Status == GameStatus.Won ? WinMessage : LoseMessage);
                break;
            }

            var direction = ReadDirection(game.Board);
            if (direction == null)
            {
                break;
            }

            game.Move(direction.Value);
        }
    }

    private static Direction? ReadDirection(Board board)
    {
        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;

            if (IsQuitKey(key))
            {
                return null;
            }

            if (IsHintKey(key))
            {
                ShowHint(board);
                continue;
            }

            var direction = MapToDirection(key);
            if (direction != null)
            {
                return direction;
            }
        }
    }

    internal static bool IsQuitKey(ConsoleKey key) => key is ConsoleKey.Q or ConsoleKey.Escape;

    internal static bool IsHintKey(ConsoleKey key) => key == ConsoleKey.H;

    internal static Direction? MapToDirection(ConsoleKey key) => key switch
    {
        ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
        ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
        ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
        ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
        _ => null,
    };

    private static void ShowHint(Board board)
    {
        var suggestion = _advisor.SuggestMove(board);
        Console.WriteLine(suggestion != null ? $"{HintPrefix}{suggestion}" : NoHintAvailableMessage);
    }

    private static void RenderBoard(Board board)
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // No console buffer available (e.g. output redirected) - skip clearing.
        }

        Console.WriteLine(Instructions);
        Console.WriteLine();
        Console.WriteLine(FormatBoard(board));
        Console.WriteLine();
    }

    internal static string FormatBoard(Board board) =>
        string.Join(Environment.NewLine, board.Matrix.Select(row =>
            string.Join(" | ", row.Select(cell => (cell?.ToString() ?? "-").PadLeft(4)))));
}
