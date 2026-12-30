using UnityEngine;

/* Works out how an arm has to bend for its hand to reach a target (inverse kinematics)
 * All positions and directions are relative to the character
 * If the limits keep the hand from the target, the arm gets as close as it can along the way there
 */
public class ArmSolver
{
    const float tiny = 0.0001f;

    private readonly float upperArm;
    private readonly float forearm;
    private readonly ArmLimits limits;

    public ArmSolver(float upperArmLength, float forearmLength, ArmLimits armLimits)
    {
        upperArm = upperArmLength;
        forearm = forearmLength;
        limits = armLimits;
    }

    /* SOLVE
     * 1 - Bring the target to a distance that the elbow can bend to
     * 2 - Place the elbow, on the side of the arm that elbowDirection points to
     * 3 - Limit the shoulder
     * 4 - Limit the elbow, with the forearm going towards the target
     * 5 - Limit the wrist
     */
    public ArmPose Solve(Vector3 shoulder, Vector3 target, Vector3 pointing, Vector3 elbowDirection)
    {
        //1
        Vector3 reach = target - shoulder;
        Vector3 aim = reach.magnitude > tiny ? reach.normalized : limits.shoulderCentre.normalized;
        float distance = Mathf.Clamp(reach.magnitude, GetReach(limits.elbowMax), GetReach(limits.elbowMin));
        target = shoulder + aim * distance;

        //2
        Vector3 side = GetElbowSide(aim, elbowDirection);
        float along = (upperArm * upperArm + distance * distance - forearm * forearm) / (2 * distance);
        float outwards = Mathf.Sqrt(Mathf.Max(upperArm * upperArm - along * along, 0));
        Vector3 upperDirection = (aim * along + side * outwards).normalized;

        //3
        upperDirection = Limit(limits.shoulderCentre.normalized, upperDirection, 0, limits.shoulderMax, side);
        Vector3 elbow = shoulder + upperDirection * upperArm;

        //4
        Vector3 forearmDirection = Limit(upperDirection, (target - elbow).normalized, limits.elbowMin, limits.elbowMax, -side);

        //5
        ArmPose pose;
        pose.elbow = elbow;
        pose.hand = elbow + forearmDirection * forearm;
        pose.pointing = Limit(forearmDirection, pointing.normalized, 0, limits.wristMax, -side);
        return pose;
    }

    //The distance from the shoulder to the hand when the elbow is bent this far
    float GetReach(float bend)
    {
        float squared = upperArm * upperArm + forearm * forearm + 2 * upperArm * forearm * Mathf.Cos(bend * Mathf.Deg2Rad);
        return Mathf.Sqrt(Mathf.Max(squared, tiny));
    }

    //The part of elbowDirection that is at a right angle to the way the arm aims
    static Vector3 GetElbowSide(Vector3 aim, Vector3 elbowDirection)
    {
        Vector3 side = Vector3.ProjectOnPlane(elbowDirection.normalized, aim);
        if (side.magnitude > tiny) return side.normalized;

        //The arm aims straight along elbowDirection. Do the same as for a hand that is slightly further forward
        side = Vector3.ProjectOnPlane(Vector3.back * Vector3.Dot(elbowDirection.normalized, aim), aim);
        if (side.magnitude > tiny) return side.normalized;
        return Vector3.ProjectOnPlane(Vector3.down, aim).normalized;
    }

    //Turn a direction so that its angle from the centre is within the limits. It turns towards the fallback if it's right on the centre
    static Vector3 Limit(Vector3 centre, Vector3 direction, float min, float max, Vector3 fallback)
    {
        float angle = Vector3.Angle(centre, direction);
        if (angle >= min && angle <= max) return direction;

        Vector3 axis = Vector3.Cross(centre, direction);
        if (axis.magnitude < tiny) axis = Vector3.Cross(centre, fallback);
        return Quaternion.AngleAxis(Mathf.Clamp(angle, min, max), axis.normalized) * centre;
    }
}
