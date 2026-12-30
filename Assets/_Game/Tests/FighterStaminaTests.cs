using NUnit.Framework;
using UnityEngine;

public class FighterStaminaTests
{
    private SwordFighterStats stats;
    private FighterStamina stamina;

    [SetUp]
    public void MakeFighter()
    {
        stats = ScriptableObject.CreateInstance<SwordFighterStats>();
        JsonUtility.FromJsonOverwrite("{\"maxStamina\":200,\"minStamina\":20,\"staminaRechargeRate\":50}", stats);
        stamina = new FighterStamina(stats);
    }

    [TearDown]
    public void RemoveStats()
    {
        Object.DestroyImmediate(stats);
    }

    [Test]
    public void StartsFull()
    {
        Assert.AreEqual(100, stamina.Percent, 0.001f);
    }

    [Test]
    public void SpendingLowersStamina()
    {
        stamina.Spend(50, 1);

        Assert.AreEqual(75, stamina.Percent, 0.001f);
    }

    [Test]
    public void StaminaStopsAtZero()
    {
        stamina.Spend(500, 1);

        Assert.AreEqual(0, stamina.Percent, 0.001f);
    }

    [Test]
    public void IsLowBelowTheMinimum()
    {
        stamina.Spend(180, 1);
        Assert.IsFalse(stamina.IsLow);

        stamina.Spend(1, 1);
        Assert.IsTrue(stamina.IsLow);
    }

    [Test]
    public void OnlyRechargesAfterTheCooldown()
    {
        stamina.Spend(100, 1);

        stamina.Recharge(0.75f);
        stamina.Recharge(0.75f);
        Assert.AreEqual(50, stamina.Percent, 0.001f);

        stamina.Recharge(1);
        Assert.AreEqual(75, stamina.Percent, 0.001f);
    }

    [Test]
    public void SpendingAgainRestartsTheCooldown()
    {
        stamina.Spend(50, 1);
        stamina.Recharge(1.5f);
        stamina.Spend(50, 1);

        stamina.Recharge(1);
        Assert.AreEqual(50, stamina.Percent, 0.001f);
    }

    [Test]
    public void DoesNotRechargePastFull()
    {
        stamina.Spend(10, 0);
        stamina.Recharge(0.1f);
        stamina.Recharge(100);

        Assert.AreEqual(100, stamina.Percent, 0.001f);
    }
}
