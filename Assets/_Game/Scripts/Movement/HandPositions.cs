using System;
using UnityEngine;

//The four corners of the area that a stance can move the sword or the shield in
[Serializable]
public class HandPositions
{
    public HandPosition topLeft;
    public HandPosition topRight;
    public HandPosition bottomLeft;
    public HandPosition bottomRight;
    //The side of the arm that the elbow goes to
    public Vector3 elbowDirection = Vector3.down;
    //How far the hand can roll, in degrees, to turn the edge of the blade towards the swing
    public float maxRoll;
}
