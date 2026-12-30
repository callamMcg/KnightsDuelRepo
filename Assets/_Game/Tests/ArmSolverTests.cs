using NUnit.Framework;
using UnityEngine;

public class ArmSolverTests
{
    const float upperArm = 0.6f;
    const float forearm = 0.5f;
    static readonly Vector3 shoulder = new Vector3(0.5f, 1.6f, 0.2f);

    private ArmLimits limits;
    private ArmSolver arm;

    [SetUp]
    public void MakeArm()
    {
        limits = new ArmLimits { shoulderCentre = Vector3.forward, shoulderMax = 90, elbowMin = 5, elbowMax = 120, wristMax = 80 };
        arm = new ArmSolver(upperArm, forearm, limits);
    }

    ArmPose Reach(Vector3 fromShoulder)
    {
        return arm.Solve(shoulder, shoulder + fromShoulder, Vector3.forward, Vector3.down);
    }

    static void AreClose(Vector3 expected, Vector3 actual)
    {
        Assert.AreEqual(0, (expected - actual).magnitude, 0.001f, "Expected " + expected + " but was " + actual);
    }

    [Test]
    public void HandReachesTheTarget()
    {
        AreClose(shoulder + new Vector3(0.2f, 0.3f, 0.7f), Reach(new Vector3(0.2f, 0.3f, 0.7f)).hand);
        AreClose(shoulder + new Vector3(-0.4f, -0.5f, 0.5f), Reach(new Vector3(-0.4f, -0.5f, 0.5f)).hand);
    }

    [Test]
    public void HandStopsOnTheWayToATargetThatIsTooFar()
    {
        ArmPose pose = Reach(new Vector3(0, 0, 5));

        Assert.AreEqual(0, pose.hand.x - shoulder.x, 0.001f);
        Assert.AreEqual(0, pose.hand.y - shoulder.y, 0.001f);
        Assert.AreEqual(1.099f, pose.hand.z - shoulder.z, 0.001f);
    }

    [Test]
    public void HandStaysOutOfATargetThatIsTooClose()
    {
        ArmPose pose = Reach(new Vector3(0, 0, 0.1f));

        Assert.AreEqual(0.557f, (pose.hand - shoulder).magnitude, 0.001f);
    }

    [Test]
    public void HandGoesToTheCentreWhenTheTargetIsTheShoulder()
    {
        AreClose(shoulder + new Vector3(0, 0, 0.557f), Reach(Vector3.zero).hand);
    }

    [Test]
    public void ElbowPointsTheWayItIsTold()
    {
        Vector3 target = shoulder + new Vector3(0, 0, 0.8f);

        Vector3 down = arm.Solve(shoulder, target, Vector3.forward, Vector3.down).elbow - shoulder;
        Vector3 right = arm.Solve(shoulder, target, Vector3.forward, Vector3.right).elbow - shoulder;

        Assert.Less(down.y, -0.1f);
        Assert.AreEqual(0, down.x, 0.001f);
        Assert.Greater(right.x, 0.1f);
        Assert.AreEqual(0, right.y, 0.001f);
    }

    [Test]
    public void ElbowIsBehindAHangingArm()
    {
        limits.shoulderMax = 130;

        ArmPose pose = Reach(new Vector3(0, -0.9f, 0));
        ArmPose slightlyForward = Reach(new Vector3(0, -0.9f, 0.01f));

        Assert.Less(slightlyForward.elbow.z, shoulder.z);
        Assert.AreEqual(0, (pose.elbow - slightlyForward.elbow).magnitude, 0.02f);
    }

    [Test]
    public void ShoulderDoesNotTurnTooFar()
    {
        limits.shoulderMax = 40;

        ArmPose pose = Reach(new Vector3(0.9f, 0, 0));

        Assert.AreEqual(40, Vector3.Angle(Vector3.forward, pose.elbow - shoulder), 0.1f);
    }

    [Test]
    public void WristOnlyTurnsUpToItsLimit()
    {
        limits.wristMax = 30;
        Vector3 target = shoulder + new Vector3(0, 0, 1.05f);

        ArmPose pose = arm.Solve(shoulder, target, Vector3.up, Vector3.down);
        Vector3 forearmDirection = pose.hand - pose.elbow;
        Assert.AreEqual(30, Vector3.Angle(forearmDirection, pose.pointing), 0.1f);
        Assert.Greater(pose.pointing.y, forearmDirection.normalized.y);

        AreClose(Vector3.forward, arm.Solve(shoulder, target, Vector3.forward, Vector3.down).pointing);
    }

    //Targets all around the shoulder, in and out of reach
    [Test]
    public void NoTargetBreaksTheArm()
    {
        limits.shoulderMax = 70;
        limits.wristMax = 50;

        for (int x = -6; x <= 6; x++)
            for (int y = -6; y <= 6; y++)
                for (int z = -6; z <= 6; z++)
                {
                    Vector3 target = new Vector3(x, y, z) * 0.25f;
                    ArmPose pose = arm.Solve(shoulder, shoulder + target, new Vector3(y, z, x + 0.5f), Vector3.down);
                    Vector3 upper = pose.elbow - shoulder;
                    Vector3 fore = pose.hand - pose.elbow;
                    string at = "Target " + target;

                    Assert.AreEqual(upperArm, upper.magnitude, 0.001f, at);
                    Assert.AreEqual(forearm, fore.magnitude, 0.001f, at);
                    Assert.AreEqual(1, pose.pointing.magnitude, 0.001f, at);
                    Assert.LessOrEqual(Vector3.Angle(Vector3.forward, upper), 70.1f, at);
                    Assert.GreaterOrEqual(Vector3.Angle(upper, fore), 4.9f, at);
                    Assert.LessOrEqual(Vector3.Angle(upper, fore), 120.1f, at);
                    Assert.LessOrEqual(Vector3.Angle(fore, pose.pointing), 50.1f, at);
                }
    }

    //A swing from the top left to the bottom right, in steps of 1 cm or less
    [Test]
    public void ArmDoesNotJumpDuringASwing()
    {
        Vector3 from = new Vector3(-0.5f, 0.6f, 0.5f);
        Vector3 to = new Vector3(0.5f, -0.7f, 0.5f);
        ArmPose last = Reach(from);

        for (int i = 1; i <= 200; i++)
        {
            ArmPose pose = Reach(Vector3.Lerp(from, to, i / 200f));
            Assert.Less((pose.hand - last.hand).magnitude, 0.03f, "Step " + i);
            Assert.Less((pose.elbow - last.elbow).magnitude, 0.03f, "Step " + i);
            last = pose;
        }
    }
}
