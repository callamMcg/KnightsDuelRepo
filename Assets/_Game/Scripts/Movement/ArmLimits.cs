using System;
using UnityEngine;

//How far the joints of an arm can turn, in degrees
[Serializable]
public class ArmLimits
{
    //The direction in the middle of everywhere the upper arm can point, relative to the character
    public Vector3 shoulderCentre = Vector3.forward;
    //The furthest the upper arm can turn away from there
    public float shoulderMax;
    //How far the elbow bends. 0 is a straight arm
    public float elbowMin;
    public float elbowMax;
    //The furthest the hand can turn away from the forearm
    public float wristMax;
}
