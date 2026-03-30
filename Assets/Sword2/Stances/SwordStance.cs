using UnityEngine;

[CreateAssetMenu(fileName = "SwordStance", menuName = "Stance/SwordStance")]
public class SwordStance : ScriptableObject
{
    //Movement stats of each limb
    [SerializeField] MovingLimbObj lShoulder;
    [SerializeField] MovingLimbObj lElbow;
    [SerializeField] MovingLimbObj lWrist;
    [SerializeField] MovingLimbObj rShoulder;
    [SerializeField] MovingLimbObj rElbow;
    [SerializeField] MovingLimbObj rWrist;
    [SerializeField] float force;
    [SerializeField] float damage;
    [SerializeField] float speed;
    [SerializeField] float staminaDrain;

    //Get functions
    public MovingLimbObj GetLShoulderMovement() { return lShoulder; }
    public MovingLimbObj GetLElbowMovement() { return lElbow; }
    public MovingLimbObj GetLWristMovement() { return lWrist; }
    public MovingLimbObj GetRShoulderMovement() { return rShoulder; }
    public MovingLimbObj GetRElbowMovement() { return rElbow; }
    public MovingLimbObj GetRWristMovement() { return rWrist; }
    public float GetForce() { return force; }
    public float GetDamage() { return damage; }
    public float GetSpeed() { return speed; }
    public float GetStaminaDrain() { return staminaDrain; }
}
