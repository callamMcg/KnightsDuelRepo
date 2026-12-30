using UnityEngine;

//Applies a stance to the arms and the sword, and remembers which one is active
public class StanceController
{
    private readonly FighterArm rightArm;
    private readonly FighterArm leftArm;
    private readonly Sword sword;

    public SwordStance Current { get; private set; }

    public StanceController(FighterArm rightArm, FighterArm leftArm, Sword sword)
    {
        this.rightArm = rightArm;
        this.leftArm = leftArm;
        this.sword = sword;
    }

    public void Set(SwordStance stance)
    {
        Current = stance;

        rightArm.ChangeArea(stance.GetSwordPositions());
        leftArm.ChangeArea(stance.GetShieldPositions());
        sword.coefficiency = stance.GetForce();
        sword.SetDamage(stance.GetDamage());
    }

    public void MoveArms(Vector2 right, Vector2 left)
    {
        rightArm.Move(right, Time.deltaTime);
        leftArm.Move(left, Time.deltaTime);
    }
}
