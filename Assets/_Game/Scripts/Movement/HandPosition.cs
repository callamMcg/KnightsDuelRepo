using System;
using UnityEngine;

//One place where a stance holds the sword or the shield
[Serializable]
public class HandPosition
{
    //From the shoulder to the hand, relative to the character. A length of 1 is a straight arm, so it fits fighters of any size
    public Vector3 position;
    //How the sword or the shield is turned, relative to the character
    //Between two corners each angle moves straight from one number to the other, so -90 to 100 turns the long way round, past 0
    public Vector3 rotation;
}
