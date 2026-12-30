using NUnit.Framework;
using UnityEngine;

public class HandMoverTests
{
    const float frame = 1 / 60f;

    static HandPosition At(Vector3 position, float pitch, float yaw)
    {
        return new HandPosition { position = position, rotation = new Vector3(pitch, yaw, 0) };
    }

    //In front of the character, and as far to the left as to the right
    static HandPositions Area()
    {
        return new HandPositions
        {
            topLeft = At(new Vector3(-0.6f, 0.4f, 0.5f), -40, -50),
            topRight = At(new Vector3(0.6f, 0.4f, 0.5f), -40, 50),
            bottomLeft = At(new Vector3(-0.6f, -0.4f, 0.5f), 20, -50),
            bottomRight = At(new Vector3(0.6f, -0.4f, 0.5f), 20, 50),
            elbowDirection = Vector3.down,
            speed = new Vector2(4, 4),
            delay = 0.1f
        };
    }

    static HandMover Hand(HandPositions area)
    {
        HandMover hand = new HandMover();
        hand.ChangeArea(area);
        hand.Move(Vector2.zero, frame);
        return hand;
    }

    static void Hold(HandMover hand, Vector2 stick, float seconds, float deltaTime = frame)
    {
        for (int i = 0; i < Mathf.RoundToInt(seconds / deltaTime); i++)
            hand.Move(stick, deltaTime);
    }

    static void AreClose(Vector3 expected, Vector3 actual, float distance = 0.001f)
    {
        Assert.Less(Vector3.Distance(expected, actual), distance, "Expected " + expected + " but was " + actual);
    }

    static void IsAt(HandPosition corner, HandMover hand)
    {
        AreClose(corner.position, hand.Position);
        Assert.Less(Quaternion.Angle(Quaternion.Euler(corner.rotation), hand.Rotation), 0.5f);
    }

    [Test]
    public void StartsInTheMiddle()
    {
        HandMover hand = Hand(Area());

        AreClose(new Vector3(0, 0, Area().topLeft.position.magnitude), hand.Position);
    }

    [Test]
    public void StickMovesTheHandToEachCorner()
    {
        HandPositions area = Area();
        HandMover hand = Hand(area);

        Hold(hand, new Vector2(-1, 1), 3);
        IsAt(area.topLeft, hand);
        Hold(hand, new Vector2(1, 1), 3);
        IsAt(area.topRight, hand);
        Hold(hand, new Vector2(1, -1), 3);
        IsAt(area.bottomRight, hand);
        Hold(hand, new Vector2(-1, -1), 3);
        IsAt(area.bottomLeft, hand);
    }

    [Test]
    public void HandStaysWhereItIsWhenTheStickIsReleased()
    {
        HandMover hand = Hand(Area());
        Hold(hand, new Vector2(1, 0), 0.05f);
        Hold(hand, Vector2.zero, 3);
        Vector3 released = hand.Position;

        Hold(hand, Vector2.zero, 3);

        AreClose(released, hand.Position);
        Assert.Greater(released.x, 0.1f);
        Assert.Less(released.x, 0.5f);
    }

    [Test]
    public void HoldingTheStickAtTheEdgeDoesNotDelayTheWayBack()
    {
        HandMover shortHold = Hand(Area());
        HandMover longHold = Hand(Area());
        Hold(shortHold, new Vector2(1, 0), 2);
        Hold(longHold, new Vector2(1, 0), 20);

        Hold(shortHold, new Vector2(-1, 0), 0.1f);
        Hold(longHold, new Vector2(-1, 0), 0.1f);

        AreClose(shortHold.Position, longHold.Position);
        Assert.Less(longHold.Position.x, 0.59f);
    }

    [Test]
    public void HandGoesAroundTheShoulderInsteadOfThroughIt()
    {
        HandPositions area = Area();
        float reach = area.topLeft.position.magnitude;
        HandMover hand = Hand(area);

        Hold(hand, new Vector2(-1, 1), 3);
        for (int i = 0; i < 120; i++)
        {
            hand.Move(new Vector2(1, 0), frame);
            Assert.AreEqual(reach, hand.Position.magnitude, 0.001f);
        }
    }

    [Test]
    public void HandMovesTheSameAtAnyFrameRate()
    {
        HandMover slow = Hand(Area());
        HandMover fast = Hand(Area());

        Hold(slow, new Vector2(1, 1), 0.2f, 1 / 30f);
        Hold(fast, new Vector2(1, 1), 0.2f, 1 / 240f);

        AreClose(fast.Position, slow.Position, 0.05f);
    }

    [Test]
    public void NewStanceMovesTheHandSmoothly()
    {
        HandPositions raised = Area();
        raised.topLeft = raised.topRight = raised.bottomLeft = raised.bottomRight = At(new Vector3(0, 0.9f, 0.1f), -90, 0);
        HandMover hand = Hand(Area());
        Vector3 before = hand.Position;

        hand.ChangeArea(raised);
        hand.Move(Vector2.zero, frame);
        Assert.Less(Vector3.Distance(before, hand.Position), 0.25f);

        Hold(hand, Vector2.zero, 3);
        AreClose(raised.topLeft.position, hand.Position);
    }

    [Test]
    public void NewStanceLeavesTheHandWhereItIsIfItCan()
    {
        HandPositions wider = Area();
        wider.topLeft = At(new Vector3(-0.7f, 0.5f, 0.2f), -60, -80);
        wider.topRight = At(new Vector3(0.7f, 0.5f, 0.2f), -60, 80);
        HandMover hand = Hand(Area());
        Hold(hand, new Vector2(1, 1), 3);
        Vector3 before = hand.Position;

        hand.ChangeArea(wider);
        Hold(hand, Vector2.zero, 3);

        AreClose(before, hand.Position, 0.08f);
        Assert.Greater(Vector3.Distance(wider.topRight.position, hand.Position), 0.2f);
    }

    //From the hip to straight up. With some rolls, the shortest turn would go behind the body
    [Test]
    public void BladeGoesStraightToANewStance([Values(-120, 0, 120)] float roll)
    {
        HandPositions hip = Area();
        hip.topLeft = hip.topRight = hip.bottomLeft = hip.bottomRight = At(new Vector3(-0.6f, -0.3f, 0.4f), 0, -90);
        HandPositions raised = Area();
        HandPosition up = At(new Vector3(0.4f, 0.5f, 0.4f), -90, 60);
        up.rotation.z = roll;
        raised.topLeft = raised.topRight = raised.bottomLeft = raised.bottomRight = up;
        HandMover hand = Hand(hip);

        hand.ChangeArea(raised);
        for (int i = 0; i < 120; i++)
        {
            hand.Move(Vector2.zero, frame);
            Assert.AreEqual(0, (hand.Rotation * Vector3.forward).z, 0.05f);
        }
        Assert.Less(Quaternion.Angle(Quaternion.Euler(up.rotation), hand.Rotation), 0.5f);
    }

    [Test]
    public void BladeRollsTowardsTheSwing()
    {
        HandPositions area = Area();
        area.maxRoll = 90;
        HandMover hand = Hand(area);

        Hold(hand, new Vector2(1, 1), 3);

        Assert.Less(Quaternion.Angle(Quaternion.Euler(-40, 50, 45), hand.Rotation), 0.5f);
    }

    [Test]
    public void NegativeRollGoesTheOtherWay()
    {
        HandPositions area = Area();
        area.maxRoll = -30;
        HandMover hand = Hand(area);

        Hold(hand, new Vector2(1, 1), 3);

        Assert.Less(Quaternion.Angle(Quaternion.Euler(-40, 50, -30), hand.Rotation), 0.5f);
    }

    [Test]
    public void HandDoesNotRollWithoutALimit()
    {
        HandMover hand = Hand(Area());

        Hold(hand, new Vector2(1, 1), 3);

        Assert.Less(Quaternion.Angle(Quaternion.Euler(-40, 50, 0), hand.Rotation), 0.5f);
    }

    //Right above the shoulder, the side below the arm changes from one frame to the next
    [Test]
    public void ElbowDoesNotJumpWhenTheHandPassesOverTheShoulder()
    {
        HandPositions area = Area();
        area.topLeft = area.bottomLeft = At(new Vector3(-0.1f, 0.8f, 0.01f), -90, 0);
        area.topRight = area.bottomRight = At(new Vector3(0.1f, 0.8f, 0.01f), -90, 0);
        HandMover hand = Hand(area);
        Hold(hand, new Vector2(-1, 0), 3);
        Vector3 start = hand.ElbowDirection;

        for (int i = 0; i < 120; i++)
        {
            Vector3 before = hand.ElbowDirection;
            hand.Move(new Vector2(1, 0), frame);
            Assert.Less(Vector3.Angle(before, hand.ElbowDirection), 30);
        }
        Assert.Greater(Vector3.Angle(start, hand.ElbowDirection), 90);
    }
}
