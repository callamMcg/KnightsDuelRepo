using System.Collections.Generic;
using UnityEngine;

//Applies a stance to the arms and the sword, and remembers which one is active
public class StanceController
{
    public enum Stances { basic, offensive, defensive, topLeft, topRight, bottomLeft, bottomRight, tired }

    private readonly Dictionary<Stances, SwordStance> stances;
    private readonly FighterArm rightArm;
    private readonly FighterArm leftArm;
    private readonly Sword2 sword;

    public Stances Current { get; private set; }

    //Values of the active stance
    public float SwingCost { get; private set; }
    public float StaminaCooldown { get; private set; }
    public float SwordSpeed { get; private set; }

    public StanceController(Dictionary<Stances, SwordStance> stances, FighterArm rightArm, FighterArm leftArm, Sword2 sword)
    {
        this.stances = stances;
        this.rightArm = rightArm;
        this.leftArm = leftArm;
        this.sword = sword;
    }

    public void Set(Stances newStance)
    {
        Current = newStance;
        SwordStance stance = stances[newStance];

        rightArm.ChangeMovement(stance.GetRShoulderMovement(), stance.GetRElbowMovement(), stance.GetRWristMovement());
        leftArm.ChangeMovement(stance.GetLShoulderMovement(), stance.GetLElbowMovement(), stance.GetLWristMovement());
        sword.coefficiency = stance.GetForce();
        sword.SetDamage(stance.GetDamage());
        SwingCost = stance.GetSwingCost();
        StaminaCooldown = stance.GetStaminaCooldown();
        SwordSpeed = stance.GetSpeed();
    }

    public void Rotate(Vector2 right, Vector2 left)
    {
        rightArm.Rotate(right);
        leftArm.Rotate(left);
    }
}
