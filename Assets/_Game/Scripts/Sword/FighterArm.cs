using UnityEngine;

//One arm of a fighter. The hand moves around the area of a stance, and the arm bends to hold it there
public class FighterArm
{
    private readonly Transform body;
    private readonly Transform shoulder;
    private readonly Transform elbow;
    private readonly Transform wrist;

    //What the arm is attached to, until it's severed
    private readonly Transform shoulderParent;
    private readonly Transform elbowParent;

    private readonly HandMover hand = new HandMover();
    private readonly ArmSolver solver;
    private readonly float length;

    public FighterArm(Transform body, Transform shoulder, Transform elbow, Transform wrist, ArmLimits limits)
    {
        this.body = body;
        this.shoulder = shoulder;
        this.elbow = elbow;
        this.wrist = wrist;
        shoulderParent = shoulder.parent;
        elbowParent = elbow.parent;

        float upperArm = Vector3.Distance(shoulder.position, elbow.position);
        float forearm = Vector3.Distance(elbow.position, wrist.position);
        length = upperArm + forearm;
        solver = new ArmSolver(upperArm, forearm, limits);
    }

    //Set where the hand can go
    public void ChangeArea(HandPositions area) { hand.ChangeArea(area); }

    /* MOVE
     * 1 - Move the hand, and work out how the arm has to bend for it
     * 2 - Turn the parts of the arm. The forearm turns the shortest way from the upper arm, so that it doesn't twist
     * 3 - Turn the hand. This can be less than the stance asks for if the wrist is at its limit
     * A part that has been severed isn't moved any more
     */
    public void Move(Vector2 input, float deltaTime)
    {
        //1
        hand.Move(input, deltaTime);
        Vector3 pointing = hand.Rotation * Vector3.forward;
        ArmPose pose = solver.Solve(Vector3.zero, hand.Position * length, pointing, hand.ElbowDirection);

        //2
        Vector3 forearm = pose.hand - pose.elbow;
        Quaternion shoulderRotation = Quaternion.LookRotation(pose.elbow, Vector3.up);
        Quaternion elbowRotation = Quaternion.FromToRotation(pose.elbow, forearm) * shoulderRotation;
        if (shoulder.parent != shoulderParent) return;
        shoulder.rotation = body.rotation * shoulderRotation;
        if (elbow.parent != elbowParent) return;
        elbow.rotation = body.rotation * elbowRotation;

        //3
        wrist.rotation = body.rotation * Quaternion.FromToRotation(pointing, pose.pointing) * hand.Rotation;
    }
}
