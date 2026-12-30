using UnityEngine;

[CreateAssetMenu(fileName = "SwordStance", menuName = "Stance/SwordStance")]
public class SwordStance : ScriptableObject
{
    //Movement stats of each limb. Not used any more, the arms follow the hand positions
    [SerializeField] MovingLimbObj lShoulder;
    [SerializeField] MovingLimbObj lElbow;
    [SerializeField] MovingLimbObj lWrist;
    [SerializeField] MovingLimbObj rShoulder;
    [SerializeField] MovingLimbObj rElbow;
    [SerializeField] MovingLimbObj rWrist;
    //Where the hands can go, and how fast
    [SerializeField] HandPositions swordPositions;
    [SerializeField] HandPositions shieldPositions;
    [SerializeField] float force;
    [SerializeField] float damage;
    [SerializeField] float speed;
    [SerializeField] float swingCost = 2;
    [SerializeField] float staminaCooldown = 0.5f;
    //Does the shield stay in place when it is hit
    [SerializeField] bool holdsShield;


    //Get functions
    public MovingLimbObj GetLShoulderMovement() { return lShoulder; }
    public MovingLimbObj GetLElbowMovement() { return lElbow; }
    public MovingLimbObj GetLWristMovement() { return lWrist; }
    public MovingLimbObj GetRShoulderMovement() { return rShoulder; }
    public MovingLimbObj GetRElbowMovement() { return rElbow; }
    public MovingLimbObj GetRWristMovement() { return rWrist; }
    public HandPositions GetSwordPositions() { return swordPositions; }
    public HandPositions GetShieldPositions() { return shieldPositions; }
    public float GetForce() { return force; }
    public float GetDamage() { return damage; }
    public float GetSpeed() { return speed; }
    public float GetSwingCost() { return swingCost; }
    public float GetStaminaCooldown() { return staminaCooldown; }
    public bool GetHoldsShield() { return holdsShield; }
}
