using UnityEngine;

[CreateAssetMenu(fileName = "SwordFightingMovement", menuName = "Scriptable Objects/SwordFightingMovement")]
public class SwordFightingMovement : ScriptableObject
{
    //Movement stats of each limb
    [SerializeField] MovingLimbObj shoulder;
    [SerializeField] MovingLimbObj elbow;
    [SerializeField] MovingLimbObj wrist;

    //Get functions
    public MovingLimbObj GetShoulderMovement() { return shoulder; }
    public MovingLimbObj GetElbowMovement() { return elbow; }
    public MovingLimbObj GetWristMovement() { return wrist; }
}
