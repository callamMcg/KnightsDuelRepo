using System;

//The values of one piece of armour, set for each fighter in their FighterDefinition
[Serializable]
public class ArmourStats
{
    public float max;
    //Damage is divided by this
    public float strength;
    //Does the armour fall off, or does breaking it kill
    public bool breakable;
}
