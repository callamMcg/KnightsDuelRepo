using UnityEngine;

public class MovingLimb : MonoBehaviour
{
    //Movement Stats
    [SerializeField] MovingLimbObj movementObj;

    //Change the Movement Stats
    public void ChangeMovement(MovingLimbObj newMovement) { movementObj = newMovement; }

    //The frame rate that the angular speed and smoothness values are tuned for
    const float tunedFrameRate = 60f;

    //Rotation Value
    Vector3 targetEulerRot;

    //Set Initial Rotation Value
    private void Start()
    {
        targetEulerRot = transform.rotation.eulerAngles;
    }

    /* ROTATE   
     * 1 - Calculate the movement of the limb, scaled so it is the same at any frame rate
     * 2 - Modify the target rotation value
     * 3 - Limit the target rotation value
     * 4 - Convert rotation value to Quaternion
     * 5 - Rotate towards the target
     */
    public void Rotate(Vector2 input, Vector3 forwardEuler)
    {
        //1
        float frames = Time.deltaTime * tunedFrameRate;
        Vector2 movement = new Vector2(input.x * movementObj.GetAngularV().x, input.y * movementObj.GetAngularV().y) * frames;
        //2
        targetEulerRot.x += movement.y;
        targetEulerRot.y += movement.x;
        if (movement.x != 0 && movement.y != 0)
            targetEulerRot.z = -Mathf.Atan(movement.y / movement.x) * Mathf.Rad2Deg;
        //3
        targetEulerRot.x = Mathf.Clamp(targetEulerRot.x, forwardEuler.x + movementObj.GetMin().x, forwardEuler.x + movementObj.GetMax().x);
        targetEulerRot.y = Mathf.Clamp(targetEulerRot.y, forwardEuler.y + movementObj.GetMin().y, forwardEuler.y + movementObj.GetMax().y);
        targetEulerRot.z = Mathf.Clamp(targetEulerRot.z, movementObj.GetMin().z, movementObj.GetMax().z);
        //4
        Quaternion targetRot = Quaternion.Euler(targetEulerRot);
        Quaternion curRot = transform.rotation;
        //5
        float smoothing = 1 - Mathf.Pow(1 - Mathf.Clamp01(movementObj.GetSmoothness()), frames);
        transform.rotation = Quaternion.Slerp(curRot, targetRot, smoothing);
    }
}
