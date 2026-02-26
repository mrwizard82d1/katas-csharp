using Bowling;

namespace TestScoreBowling;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
    
    [Test]
    public void RollTwoGutterBallsScoreZeroForFrame()
    {
        var frame = new Frame();
        frame.Roll(0);
        frame.Roll(0);
        Assert.That(frame.Score(), Is.EqualTo(0));
    }
}