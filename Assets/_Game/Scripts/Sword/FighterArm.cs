using UnityEngine;

//The three moving limbs that make up one arm
public class FighterArm
{
    private readonly Transform body;
    private readonly MovingLimb shoulder;
    private readonly MovingLimb elbow;
    private readonly MovingLimb wrist;

    public FighterArm(Transform body, MovingLimb shoulder, MovingLimb elbow, MovingLimb wrist)
    {
        this.body = body;
        this.shoulder = shoulder;
        this.elbow = elbow;
        this.wrist = wrist;
    }

    //Set the limits and the speed of the limbs
    public void ChangeMovement(MovingLimbObj newShoulder, MovingLimbObj newElbow, MovingLimbObj newWrist)
    {
        shoulder.ChangeMovement(newShoulder);
        elbow.ChangeMovement(newElbow);
        wrist.ChangeMovement(newWrist);
    }

    //Rotate the limbs using a 2D Vector, each one relative to the limb it is attached to
    public void Rotate(Vector2 rotation)
    {
        wrist.Rotate(rotation, elbow.transform.eulerAngles);
        elbow.Rotate(rotation, shoulder.transform.eulerAngles);
        shoulder.Rotate(rotation, body.eulerAngles);
    }
}
