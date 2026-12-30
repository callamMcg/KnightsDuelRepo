using NUnit.Framework;
using UnityEngine;

public class ReboundTests
{
    Transform body;

    [SetUp]
    public void SetUp() { body = new GameObject("Body").transform; }

    [TearDown]
    public void TearDown() { Object.DestroyImmediate(body.gameObject); }

    static void AreClose(Vector2 expected, Vector2 actual)
    {
        Assert.Less(Vector2.Distance(expected, actual), 0.001f, "Expected " + expected + " but was " + actual);
    }

    //In a match the fighters face each other at -90 and 90
    [Test]
    public void HandIsPushedAwayWhicheverWayTheFighterFaces([Values(-90f, 0f, 45f, 90f, 180f)] float facing)
    {
        body.rotation = Quaternion.Euler(0, facing, 0);
        AreClose(Vector2.right, SwordController.GetReboundInput(body, body.right, 1));
        AreClose(Vector2.left, SwordController.GetReboundInput(body, -body.right, 1));
        AreClose(Vector2.up, SwordController.GetReboundInput(body, Vector3.up, 1));
    }

    [Test]
    public void CoefficiencyMultipliesThePush()
    {
        AreClose(Vector2.right * 40, SwordController.GetReboundInput(body, body.right, 40));
    }
}
