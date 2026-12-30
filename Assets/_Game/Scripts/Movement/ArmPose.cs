using UnityEngine;

//Where an arm is, relative to the character
public struct ArmPose
{
    public Vector3 elbow;
    public Vector3 hand;
    //The way the hand points, which is also the way the blade or the shield points
    public Vector3 pointing;
}
