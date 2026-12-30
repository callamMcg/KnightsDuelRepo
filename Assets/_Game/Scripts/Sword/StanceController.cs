using UnityEngine;

//Applies a stance to the arms and the sword, and remembers which one is active
public class StanceController
{
    private readonly FighterArm rightArm;
    private readonly FighterArm leftArm;
    private readonly Sword sword;

    public SwordStance Current { get; private set; }

    //The stance to take once the arms can change again
    private SwordStance waiting;

    public StanceController(FighterArm rightArm, FighterArm leftArm, Sword sword)
    {
        this.rightArm = rightArm;
        this.leftArm = leftArm;
        this.sword = sword;
    }

    public void Set(SwordStance stance)
    {
        Current = stance;
        waiting = null;

        rightArm.ChangeArea(stance.GetSwordPositions());
        leftArm.ChangeArea(stance.GetShieldPositions());
        sword.coefficiency = stance.GetForce();
        sword.SetDamage(stance.GetDamage());
    }

    //Remember a stance for later. Any other stance that is set before then replaces it
    public void SetLater(SwordStance stance) { waiting = stance; }

    public void SetWaiting()
    {
        if (waiting != null) Set(waiting);
    }

    public void MoveArms(Vector2 right, Vector2 left)
    {
        rightArm.Move(right, Time.deltaTime);
        leftArm.Move(left, Time.deltaTime);
    }
}
