using NUnit.Framework;

public class ArmourHealthTests
{
    static ArmourHealth Make(bool breakable)
    {
        return new ArmourHealth(new ArmourStats { max = 100, strength = 2, breakable = breakable });
    }

    [Test]
    public void StrengthDividesDamage()
    {
        ArmourHealth armour = Make(true);
        armour.TakeDamage(20);

        Assert.AreEqual(90, armour.Percent, 0.001f);
    }

    [Test]
    public void NothingGetsThroughTheFirstHalf()
    {
        ArmourHealth armour = Make(true);

        Assert.AreEqual(0, armour.TakeDamage(100), 0.001f);
        Assert.AreEqual(50, armour.Percent, 0.001f);
    }

    [Test]
    public void MoreGetsThroughAsTheArmourWearsDown()
    {
        ArmourHealth armour = Make(true);
        armour.TakeDamage(100);

        Assert.AreEqual(6, armour.TakeDamage(20), 0.001f);
        Assert.AreEqual(7, armour.TakeDamage(20), 0.001f);
    }

    [Test]
    public void BreakableArmourFallsOffAtZero()
    {
        ArmourHealth armour = Make(true);
        armour.TakeDamage(198);
        Assert.IsFalse(armour.IsBroken);

        armour.TakeDamage(2);
        Assert.IsTrue(armour.IsBroken);
        Assert.IsFalse(armour.IsFatal);
    }

    [Test]
    public void UnbreakableArmourKillsOnceBeatenFarEnough()
    {
        ArmourHealth armour = Make(false);
        armour.TakeDamage(200);
        Assert.IsFalse(armour.IsFatal);

        armour.TakeDamage(100);
        Assert.IsTrue(armour.IsFatal);
        Assert.IsFalse(armour.IsBroken);
        Assert.AreEqual(0, armour.Percent, 0.001f);
    }
}
