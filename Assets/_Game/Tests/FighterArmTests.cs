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

    //An area with a different position and rotation in each corner
    static HandPositions Wide()
    {
        return new HandPositions
        {
            topLeft = new HandPosition { position = new Vector3(-0.3f, 0.4f, 0.6f), rotation = new Vector3(-60, -30, 0) },
            topRight = new HandPosition { position = new Vector3(0.5f, 0.4f, 0.6f), rotation = new Vector3(-60, 30, 0) },
            bottomLeft = new HandPosition { position = new Vector3(-0.3f, -0.4f, 0.6f), rotation = new Vector3(10, -30, 0) },
            bottomRight = new HandPosition { position = new Vector3(0.5f, -0.4f, 0.6f), rotation = new Vector3(10, 30, 0) },
            delay = 0.1f
        };
    }

    [Test]
    public void ShowPutsTheHandThereRightAway()
    {
        HandPositions area = Wide();
        Hold(1);

        arm.Show(area, new Vector2(1, 0));
        AreClose(arm.ToWorld(area.bottomRight.position), wrist.position);
        AreClose(Quaternion.Euler(area.bottomRight.rotation) * Vector3.forward, wrist.rotation * Vector3.forward);
        arm.Show(area, new Vector2(0, 1));
        AreClose(arm.ToWorld(area.topLeft.position), wrist.position);
    }

    [Test]
    public void ShowPutsTheElbowOnItsSideRightAway()
    {
        HandPositions area = Holding(new Vector3(0, 0, 0.7f));
        Hold(1);

        area.elbowDirection = Vector3.right;
        arm.Show(area, Vector2.zero);
        Assert.Greater(elbow.position.x, shoulder.position.x + 0.2f);
        AreClose(new Vector3(elbow.position.x, shoulder.position.y, elbow.position.z), elbow.position);
    }

    [Test]
    public void WorldPositionsFollowTheSizeAndTurnOfTheCharacter([Values(1f, 1.25f)] float size)
    {
        TearDown();
        Build(size);
        body.position = new Vector3(3, 0.7f, -2);
        body.rotation = Quaternion.Euler(0, 180, 0);

        AreClose(shoulder.position + new Vector3(0, 0, -1.1f * size), arm.ToWorld(Vector3.forward));
        AreClose(new Vector3(0.2f, -0.3f, 0.5f), arm.FromWorld(arm.ToWorld(new Vector3(0.2f, -0.3f, 0.5f))));
    }

    [Test]
    public void MissIsHowFarTheHandStaysAway()
    {
        Assert.IsTrue(arm.GetMiss(Holding(new Vector3(0, 0, 0.8f)), Vector2.zero).IsReached());

        ArmMiss miss = arm.GetMiss(Holding(new Vector3(0, 0, 1.5f)), Vector2.zero);
        Assert.AreEqual(0.55f, miss.distance, 0.01f);
        Assert.IsFalse(miss.IsReached());
    }

    [Test]
    public void MissIsHowFarTheWristStaysAway()
    {
        HandPositions backwards = Holding(new Vector3(0, 0, 0.99f));
        backwards.topLeft.rotation = new Vector3(0, 180, 0);

        ArmMiss miss = arm.GetMiss(backwards, Vector2.zero);
        Assert.Less(miss.distance, 0.01f);
        Assert.AreEqual(80, miss.angle, 15);
        Assert.IsFalse(miss.IsReached());
    }
}
