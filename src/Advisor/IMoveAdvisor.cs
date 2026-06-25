using Engine;

namespace Advisor;

public interface IMoveAdvisor
{
    Direction? SuggestMove(Board board);
}
