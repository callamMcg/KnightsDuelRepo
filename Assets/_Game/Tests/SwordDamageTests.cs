using NUnit.Framework;

public class SwordDamageTests
{
    [Test]
    public void NormalSwingIsUnchanged()
    {
        Assert.AreEqual(1, Sword.SpeedModifier(5, 5), 0.001f);
    }

    [Test]
    public void SlowTouchDealsHalf()
    {
        Assert.AreEqual(0.5f, Sword.SpeedModifier(0, 5), 0.001f);
    }

    [Test]
    public void FastSwingDealsAtMostDouble()
    {
        Assert.AreEqual(1.6f, Sword.SpeedModifier(8, 5), 0.001f);
        Assert.AreEqual(2, Sword.SpeedModifier(100, 5), 0.001f);
    }
}
