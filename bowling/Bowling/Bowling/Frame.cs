namespace Bowling;

public class Frame
{
    public int FirstRoll = 0;
    public int SecondRoll = 0;

    public int Score()
    {
        return FirstRoll + SecondRoll;
    }
}