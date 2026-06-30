namespace Engine;

public sealed class Game
{
    public Board Board { get; private set; }
    public GameStatus Status { get; private set; }

    public Game() : this(GameAction.SpawnInitialize())
    {
    }

    public Game(Board board)
    {
        Board = board;
        Status = board.Evaluate();
    }

    public void Move(Direction direction)
    {
        var previousBoard = Board;
        Board = GameAction.Move(Board, direction);

        if (!previousBoard.HasSameValues(Board))
        {
            Board = GameAction.SpawnMove(Board);
        }

        Status = Board.Evaluate();
    }
}