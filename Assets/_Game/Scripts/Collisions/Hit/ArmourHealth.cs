using UnityEngine;

//What is left of one piece of armour, and how much of a blow gets through it
public class ArmourHealth
{
    private readonly ArmourStats stats;
    private readonly float min;
    private float current;

    public ArmourHealth(ArmourStats armourStats)
    {
        stats = armourStats;
        current = stats.max;
        //Unbreakable armour can be beaten past 0, down to the point where the blows kill
        min = stats.breakable ? 0 : -stats.max / 2;
    }

    public float Percent { get { return Mathf.Max(current, 0) * 100 / stats.max; } }
    //Is the armour so damaged that it falls off
    public bool IsBroken { get { return stats.breakable && current <= 0; } }
    //Is armour that can't fall off so damaged that the blows kill
    public bool IsFatal { get { return !stats.breakable && current <= min; } }

    //Returns the damage that reaches the fighter. Nothing does until less than half of the armour is left
    public float TakeDamage(float damage)
    {
        damage /= stats.strength;
        current = Mathf.Clamp(current - damage, min, stats.max);

        float armourLeft = Percent / 100;
        return armourLeft < 0.5f ? damage * (1 - armourLeft) : 0;
    }
}
