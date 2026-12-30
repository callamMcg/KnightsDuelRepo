using NUnit.Framework;

public class FighterHealthTests
{
    private FighterHealth health;
    private int damaged;
    private int died;

    [SetUp]
    public void MakeFighter()
    {
        health = new FighterHealth(80);
        damaged = 0;
        died = 0;
        health.Damaged += () => damaged++;
        health.Died += () => died++;
    }

    [Test]
    public void DamageLowersHealth()
    {
        health.TakeDamage(20);

        Assert.AreEqual(75, health.Percent, 0.001f);
        Assert.AreEqual(1, damaged);
        Assert.IsFalse(health.IsDead);
    }

    [Test]
    public void DiesAtExactlyZero()
    {
        health.TakeDamage(80);

        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(1, died);
    }

    [Test]
    public void HealthStopsAtZero()
    {
        health.TakeDamage(500);

        Assert.AreEqual(0, health.Percent, 0.001f);
    }

    [Test]
    public void TheDeadFeelNothing()
    {
        health.TakeDamage(80);
        health.TakeDamage(10);
        health.Kill();

        Assert.AreEqual(1, damaged);
        Assert.AreEqual(1, died);
    }

    [Test]
    public void KillingIsNotDamage()
    {
        health.Kill();

        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(0, damaged);
        Assert.AreEqual(1, died);
    }
}
