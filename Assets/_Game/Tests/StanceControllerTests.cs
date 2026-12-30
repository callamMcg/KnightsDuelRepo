using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class StanceControllerTests
{
    readonly List<Object> made = new List<Object>();
    SwordStance basic;
    SwordStance offensive;
    SwordStance tired;
    StanceController stance;

    GameObject Make(string name)
    {
        GameObject thing = new GameObject(name);
        made.Add(thing);
        return thing;
    }

    SwordStance MakeStance(float damage)
    {
        SwordStance newStance = ScriptableObject.CreateInstance<SwordStance>();
        JsonUtility.FromJsonOverwrite("{\"damage\":" + damage + "}", newStance);
        made.Add(newStance);
        return newStance;
    }

    FighterArm MakeArm(Transform body)
    {
        Transform shoulder = Make("Shoulder").transform;
        Transform elbow = Make("Elbow").transform;
        Transform wrist = Make("Wrist").transform;
        elbow.position = Vector3.forward * 0.6f;
        wrist.position = Vector3.forward * 1.1f;
        return new FighterArm(body, shoulder, elbow, wrist, new ArmLimits());
    }

    [SetUp]
    public void SetUp()
    {
        basic = MakeStance(8);
        offensive = MakeStance(12);
        tired = MakeStance(1);

        Transform body = Make("Body").transform;
        stance = new StanceController(MakeArm(body), MakeArm(body), Make("Sword").AddComponent<Sword>());
        stance.Set(offensive);
    }

    [TearDown]
    public void TearDown()
    {
        foreach (Object thing in made) Object.DestroyImmediate(thing);
        made.Clear();
    }

    //Letting go of a stance button during a rebound
    [Test]
    public void WaitingStanceIsTakenLater()
    {
        stance.SetLater(basic);
        Assert.AreSame(offensive, stance.Current);

        stance.SetWaiting();
        Assert.AreSame(basic, stance.Current);
    }

    [Test]
    public void LastWaitingStanceWins()
    {
        stance.SetLater(basic);
        stance.SetLater(offensive);
        stance.SetLater(basic);
        stance.SetWaiting();
        Assert.AreSame(basic, stance.Current);
    }

    [Test]
    public void NothingChangesWithoutAWaitingStance()
    {
        stance.SetWaiting();
        Assert.AreSame(offensive, stance.Current);
    }

    //A fighter who gets tired during a rebound stays tired after it
    [Test]
    public void AnotherStanceReplacesTheWaitingOne()
    {
        stance.SetLater(basic);
        stance.Set(tired);
        stance.SetWaiting();
        Assert.AreSame(tired, stance.Current);
    }

    [Test]
    public void WaitingStanceIsOnlyTakenOnce()
    {
        stance.SetLater(basic);
        stance.SetWaiting();
        stance.Set(offensive);
        stance.SetWaiting();
        Assert.AreSame(offensive, stance.Current);
    }
}
