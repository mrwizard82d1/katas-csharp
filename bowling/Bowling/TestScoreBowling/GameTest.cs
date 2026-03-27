using Bowling;

namespace TestScoreBowling;

[TestFixture]
public class GameTest
{
    [Test]
    public void ConstructedGameHas10Frames()
    {
        var sut = new Game();
        Assert.That(sut.Frames, Has.Length.EqualTo(10));
    }
}