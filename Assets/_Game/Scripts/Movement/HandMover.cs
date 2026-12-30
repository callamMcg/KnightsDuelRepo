using UnityEngine;

/* Moves a hand around the area of a stance. Everything is relative to the character
 * The stick moves a target around the area, and the target stays where it is when the stick is released
 * The hand follows the target smoothly, also when a new stance moves it
 */
public class HandMover
{
    const float tiny = 0.0001f;

    private HandPositions area;
    //Where the target is in the area. (0, 0) is the bottom left corner and (1, 1) is the top right
    private Vector2 place = new Vector2(0.5f, 0.5f);
    private float roll;
    private bool started;

    //From the shoulder to the hand. A length of 1 is a straight arm
    public Vector3 Position { get; private set; }
    public Quaternion Rotation { get; private set; }
    //The side of the arm that the elbow is on
    public Vector3 ElbowDirection { get; private set; }

    //Go to another stance, starting at the place in its area that is closest to the target, so that the hand moves as little as it can
    public void ChangeArea(HandPositions newArea)
    {
        if (area != null && newArea != area)
            place = newArea.GetClosestPlace(area.GetPosition(place));
        area = newArea;
    }

    //Be at a place in an area right away
    public void Jump(HandPositions newArea, Vector2 newPlace)
    {
        area = newArea;
        place = newPlace;
        roll = 0;
        started = false;
        ElbowDirection = Vector3.zero;
        Move(Vector2.zero, 0);
    }

    /* MOVE
     * 1 - Move the target
     * 2 - Roll the edge of the blade towards the swing
     * 3 - Follow the target. The first time, start right on it
     * 4 - Turn the elbow around the arm towards the side that the stance wants
     */
    public void Move(Vector2 input, float deltaTime)
    {
        //1
        place.x = Mathf.Clamp01(place.x + input.x * area.speed.x * deltaTime);
        place.y = Mathf.Clamp01(place.y + input.y * area.speed.y * deltaTime);

        //2
        if (input.x != 0 && input.y != 0)
            roll = Mathf.Atan(input.y / input.x) * Mathf.Rad2Deg * Mathf.Sign(area.maxRoll);
        roll = Mathf.Clamp(roll, -Mathf.Abs(area.maxRoll), Mathf.Abs(area.maxRoll));

        //3
        float follow = started && area.delay > 0 ? 1 - Mathf.Exp(-deltaTime / area.delay) : 1;
        started = true;
        Quaternion target = Quaternion.Euler(area.GetRotation(place)) * Quaternion.Euler(0, 0, roll);
        Position = Vector3.Slerp(Position, area.GetPosition(place), follow);
        Rotation = follow < 1 ? TurnTowards(target, follow) : target;

        //4
        Vector3 side = Vector3.ProjectOnPlane(ElbowDirection, Position);
        Vector3 targetSide = Vector3.ProjectOnPlane(area.elbowDirection, Position);
        if (side.magnitude < tiny) side = targetSide;
        //While the arm points straight along the direction that the stance wants, no side is better than the others
        else if (targetSide.magnitude > tiny)
            side = Quaternion.AngleAxis(Vector3.SignedAngle(side, targetSide, Position) * follow, Position) * side;
        ElbowDirection = side.normalized;
    }

    //Point the shortest way to where the target points, and roll along the way. Doing both in one turn can swing a blade through the body
    Quaternion TurnTowards(Quaternion target, float follow)
    {
        Vector3 pointing = target * Vector3.forward;
        Quaternion turn = Quaternion.FromToRotation(Rotation * Vector3.forward, pointing);
        float rollLeft = Vector3.SignedAngle(turn * Rotation * Vector3.up, target * Vector3.up, pointing);
        Quaternion turned = Quaternion.Slerp(Quaternion.identity, turn, follow) * Rotation * Quaternion.Euler(0, 0, rollLeft * follow);
        return turned.normalized;
    }
}
