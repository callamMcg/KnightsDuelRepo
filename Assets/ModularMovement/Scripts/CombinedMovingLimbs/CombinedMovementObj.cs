using UnityEngine;

[CreateAssetMenu(fileName = "CombinedMovementObj", menuName = "Scriptable Objects/CombinedMovementObj")]
public class CombinedMovementObj : ScriptableObject
{
    //Movement stats of each limb
    [SerializeField] MovingLimbObj shoulder;
    [SerializeField] MovingLimbObj wrist;

    //Get functions
    public MovingLimbObj GetShoulderMovement() { return shoulder; }
    public MovingLimbObj GetWristMovement() { return wrist; }
}
