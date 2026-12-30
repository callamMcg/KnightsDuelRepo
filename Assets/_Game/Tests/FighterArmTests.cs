using NUnit.Framework;
using UnityEngine;

public class FighterArmTests
{
    Transform body;
    Transform shoulder;
    Transform elbow;
    Transform wrist;
    FighterArm arm;

    static Transform Joint(string name, Transform parent, Vector3 position)
    {
        Transform joint = new GameObject(name).transform;
        joint.SetParent(parent);
        joint.localPosition = position;
        return joint;
    }

    //An arm that holds its hand in one place
    void Build(float size)
    {
        body = new GameObject("Body").transform;
        shoulder = Joint("Shoulder", body, new Vector3(0.5f, 1.5f, 0));
        elbow = Joint("Elbow", shoulder, new Vector3(0, 0, 0.6f * size));
        wrist = Joint("Wrist", elbow, new Vector3(0, 0, 0.5f * size));

        ArmLimits limits = new ArmLimits { shoulderMax = 100, elbowMin = 5, elbowMax = 125, wristMax = 100 };
        arm = new FighterArm(body, shoulder, elbow, wrist, limits);
        arm.ChangeArea(Holding(new Vector3(0.2f, 0.1f, 0.7f)));
    }

    static HandPositions Holding(Vector3 position)
    {
        HandPosition hand = new HandPosition { position = position, rotation = new Vector3(-30, 20, 0) };
        return new HandPositions { topLeft = hand, topRight = hand, bottomLeft = hand, bottomRight = hand, delay = 0.1f };
    }

    void Hold(float seconds)
    {
        for (int i = 0; i < seconds * 60; i++)
            arm.Move(Vector2.zero, 1 / 60f);
    }

    [SetUp]
    public void SetUp() { Build(1); }

    [TearDown]
    public void TearDown()
    {
        foreach (Transform part in new[] { wrist, elbow, shoulder, body })
            Object.DestroyImmediate(part.gameObject);
    }

    static void AreClose(Vector3 expected, Vector3 actual)
    {
        Assert.Less(Vector3.Distance(expected, actual), 0.002f, "Expected " + expected + " but was " + actual);
    }

    [Test]
    public void HandGoesToItsPosition()
    {
        Hold(1);

        AreClose(shoulder.position + new Vector3(0.2f, 0.1f, 0.7f) * 1.1f, wrist.position);
        AreClose(Quaternion.Euler(-30, 20, 0) * Vector3.forward, wrist.rotation * Vector3.forward);
        Assert.Less(elbow.position.y, shoulder.position.y);
    }

    [Test]
    public void HandStaysInPlaceRelativeToTheCharacter()
    {
        body.position = new Vector3(3, 0, -2);
        body.rotation = Quaternion.Euler(0, 130, 0);
        Hold(1);

        Quaternion turned = Quaternion.Euler(0, 130, 0);
        AreClose(shoulder.position + turned * new Vector3(0.2f, 0.1f, 0.7f) * 1.1f, wrist.position);
        AreClose(turned * Quaternion.Euler(-30, 20, 0) * Vector3.forward, wrist.rotation * Vector3.forward);
    }

    [Test]
    public void LongerArmReachesFurther()
    {
        TearDown();
        Build(1.25f);
        Hold(1);

        AreClose(shoulder.position + new Vector3(0.2f, 0.1f, 0.7f) * 1.1f * 1.25f, wrist.position);
    }

    [Test]
    public void SeveredForearmIsLeftAlone()
    {
        Hold(1);
        elbow.SetParent(null);
        Quaternion forearm = elbow.rotation;
        Quaternion hand = wrist.rotation;
        Quaternion upperArm = shoulder.rotation;

        arm.ChangeArea(Holding(new Vector3(-0.5f, 0.6f, 0.1f)));
        Hold(1);

        Assert.Less(Quaternion.Angle(forearm, elbow.rotation), 0.1f);
        Assert.Less(Quaternion.Angle(hand, wrist.rotation), 0.1f);
        Assert.Greater(Quaternion.Angle(upperArm, shoulder.rotation), 10);
    }

    [Test]
    public void SeveredArmIsLeftAlone()
    {
        Hold(1);
        shoulder.SetParent(null);
        Quaternion upperArm = shoulder.rotation;
        Quaternion forearm = elbow.rotation;

        arm.ChangeArea(Holding(new Vector3(-0.5f, 0.6f, 0.1f)));
        Hold(1);

        Assert.Less(Quaternion.Angle(upperArm, shoulder.rotation), 0.1f);
        Assert.Less(Quaternion.Angle(forearm, elbow.rotation), 0.1f);
    }
}
