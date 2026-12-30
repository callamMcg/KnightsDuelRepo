using UnityEngine;

//Applies a stance to the arms and the sword, and remembers which one is active
public class StanceController
{
    private readonly FighterArm rightArm;
    private readonly FighterArm leftArm;
    private readonly Sword2 sword;

    public SwordStance Current { get; private set; }

    public StanceController(FighterArm rightArm, FighterArm leftArm, Sword2 sword)
    {
        this.rightArm = rightArm;
        this.leftArm = leftArm;
        this.sword = sword;
    }

    public void Set(SwordStance stance)
    {
        Current = stance;

        rightArm.ChangeMovement(stance.GetRShoulderMovement(), stance.GetRElbowMovement(), stance.GetRWristMovement());
        leftArm.ChangeMovement(stance.GetLShoulderMovement(), stance.GetLElbowMovement(), stance.GetLWristMovement());
        sword.coefficiency = stance.GetForce();
        sword.SetDamage(stance.GetDamage());
    }

    public void Rotate(Vector2 right, Vector2 left)
    {
        rightArm.Rotate(right);
        leftArm.Rotate(left);
    }
}
