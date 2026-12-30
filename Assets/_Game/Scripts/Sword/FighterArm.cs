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

    //Put the arm at a place in an area right away, for showing a stance
    public void Show(HandPositions area, Vector2 place)
    {
        hand.Jump(area, place);
        Pose();
    }

    //Where a hand position is in the world, and the other way around
    public Vector3 ToWorld(Vector3 position) { return shoulder.position + body.rotation * position * length; }
    public Vector3 FromWorld(Vector3 position) { return Quaternion.Inverse(body.rotation) * (position - shoulder.position) / length; }

    //How far the limits of the arm keep it from a place in an area
    public ArmMiss GetMiss(HandPositions area, Vector2 place)
    {
        Vector3 position = area.GetPosition(place) * length;
        Vector3 pointing = Quaternion.Euler(area.GetRotation(place)) * Vector3.forward;
        ArmPose pose = solver.Solve(Vector3.zero, position, pointing, area.elbowDirection);

        ArmMiss miss;
        miss.distance = Vector3.Distance(position, pose.hand);
        miss.angle = Vector3.Angle(pointing, pose.pointing);
        return miss;
    }

    //Move the hand, and bend the arm to follow it
    public void Move(Vector2 input, float deltaTime)
    {
        hand.Move(input, deltaTime);
        Pose();
    }

    /* POSE
     * 1 - Work out how the arm has to bend for the hand
     * 2 - Turn the parts of the arm. The forearm turns the shortest way from the upper arm, so that it doesn't twist
     * 3 - Turn the hand. This can be less than the stance asks for if the wrist is at its limit
     * A part that has been severed isn't moved any more
     */
    void Pose()
    {
        //1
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
