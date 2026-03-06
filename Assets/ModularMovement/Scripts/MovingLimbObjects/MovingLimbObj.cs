using UnityEngine;

[CreateAssetMenu(fileName = "MovingLimbObj", menuName = "Scriptable Objects/MovingLimbObj")]
public class MovingLimbObj : ScriptableObject
{
    //Limits of Rotation
    [SerializeField] Vector3 minRot;
    [SerializeField] Vector3 maxRot;
    //Angular Speed of Rotation
    [SerializeField] Vector2 angularV;
    //Speed of tilt
    [SerializeField] float zRotSpeed;
    //Smoothness of the rotation
    [SerializeField] float smoothness;

    //Get functions
    public Vector3 GetMin() { return minRot; }
    public Vector3 GetMax() { return maxRot; }
    public Vector2 GetAngularV() { return angularV; }
    public float GetZRotSpeed() { return zRotSpeed; }
    public float GetSmoothness() { return smoothness; }
}
