//How far an arm stays away from where a stance wants it, because of the limits of its joints
public struct ArmMiss
{
    //Less than this is too small to see
    public const float maxDistance = 0.02f;
    public const float maxAngle = 2;

    //From the hand to where it should be, in metres
    public float distance;
    //Between the way the hand points and the way it should point, in degrees
    public float angle;

    public bool IsReached() { return distance < maxDistance && angle < maxAngle; }
}
