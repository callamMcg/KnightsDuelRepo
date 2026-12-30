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
    //How far the hand can roll, in degrees, to turn the edge of the blade towards the swing. A negative number rolls it the other way
    public float maxRoll;
    //How fast the stick moves the hand sideways and up, in areas per second. The speed of the stance multiplies it
    public Vector2 speed = Vector2.one;
    //How far the hand is behind the stick, in seconds. Higher is smoother and heavier
    public float delay = 0.2f;

    //The position at a place in the area. (0, 0) is the bottom left corner and (1, 1) is the top right
    public Vector3 GetPosition(Vector2 place)
    {
        //Along an arc around the shoulder, because a straight line would pull the hand in towards the body
        Vector3 bottom = Vector3.Slerp(bottomLeft.position, bottomRight.position, place.x);
        Vector3 top = Vector3.Slerp(topLeft.position, topRight.position, place.x);
        return Vector3.Slerp(bottom, top, place.y);
    }

    //The rotation at a place in the area
    public Vector3 GetRotation(Vector2 place)
    {
        Vector3 bottom = Vector3.Lerp(bottomLeft.rotation, bottomRight.rotation, place.x);
        Vector3 top = Vector3.Lerp(topLeft.rotation, topRight.rotation, place.x);
        return Vector3.Lerp(bottom, top, place.y);
    }

    //The place in the area that is closest to a position. Starts in the middle and looks around it in smaller and smaller steps
    public Vector2 GetClosestPlace(Vector3 position)
    {
        Vector2 closest = new Vector2(0.5f, 0.5f);
        float distance = Vector3.Distance(GetPosition(closest), position);
        for (float step = 0.25f; step > 0.002f; step *= 0.7f)
        {
            Vector2 middle = closest;
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    Vector2 place = new Vector2(Mathf.Clamp01(middle.x + x * step), Mathf.Clamp01(middle.y + y * step));
                    float newDistance = Vector3.Distance(GetPosition(place), position);
                    if (newDistance >= distance) continue;
                    closest = place;
                    distance = newDistance;
                }
            }
        }
        return closest;
    }
}
