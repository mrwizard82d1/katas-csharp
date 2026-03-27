namespace Bowling;

public class Game
{
    public IList<Frame> Frames { get; } = new Frame[10];
}