using Bowling;

namespace TestScoreBowling;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
    
    [Test]
    public void NoRollsYetScoreZeroForFrame()
    {
        var frame = new Frame();
        Assert.That(frame.Score(), Is.EqualTo(0));
    }
    
    [TestCase(0, 0, 0)]
    [TestCase(0, 7, 7)]
    [TestCase(3, 0, 3)]
    public void OpenFrameScoredCorrectly(int firstRoll, int secondRoll, int expectedScore)
    {
        var frame = new Frame
        {
            FirstRoll = firstRoll,
            SecondRoll = secondRoll
        };
        Assert.That(frame.Score(), Is.EqualTo(expectedScore));
    }
}