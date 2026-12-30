using UnityEngine;

//Moves and turns the whole body of a fighter
public class FighterMovement
{
    //Distances smaller than this don't matter, in metres
    const float tiny = 0.01f;

    private readonly Transform body;
    private readonly SwordFighterStats stats;
    private readonly SwordGameMode arena;

    //Where the fighter is going, or where they stopped
    public Vector3 Target { get; private set; }
    private bool moving;
    private Vector3 look;
    private Quaternion fallenRotation;

    public FighterMovement(Transform fighterBody, SwordFighterStats fighterStats, SwordGameMode gameMode)
    {
        body = fighterBody;
        stats = fighterStats;
        arena = gameMode;
        Target = body.position;
    }

    /* STEP
     * 1 - Step in the direction of the input, relative to the way the fighter is facing
     * 2 - Don't end closer to the enemy than the minimum distance. They can be stepping too, so this is for where they are and where they are going
     * 3 - The walls of the arena can move the end of the step back towards the enemy. Take a smaller step then
     */
    public void Step(Vector2 direction, FighterMovement enemy, float minDistance)
    {
        Vector3 toEnemy = GetPath(enemy.body.position);
        Vector3 toEnemyTarget = GetPath(enemy.Target);

        //1
        Vector2 input = direction * stats.GetStepDistance();
        Vector3 step = body.forward * input.y + body.right * input.x;

        //2
        step = KeepDistance(step, toEnemy, minDistance);
        step = KeepDistance(step, toEnemyTarget, minDistance);

        //3
        step = arena.ClampToArena(body.position + step) - body.position;
        while (IsTooClose(step, toEnemy, minDistance) || IsTooClose(step, toEnemyTarget, minDistance))
            step *= 0.8f;

        MoveTo(body.position + step);
    }

    //The way to a point, along the ground
    Vector3 GetPath(Vector3 point)
    {
        Vector3 path = point - body.position;
        path.y = 0;
        return path;
    }

    //Shorten the part of a step that goes towards the enemy, if it would end too close to them. The part that goes around them stays the same
    static Vector3 KeepDistance(Vector3 step, Vector3 toEnemy, float minDistance)
    {
        Vector3 towards = toEnemy.normalized;
        float closer = Vector3.Dot(step, towards);
        float around = (step - towards * closer).magnitude;

        float gap = Mathf.Sqrt(Mathf.Max(minDistance * minDistance - around * around, 0));
        float allowed = Mathf.Max(toEnemy.magnitude - gap, 0);
        return step - towards * Mathf.Max(closer - allowed, 0);
    }

    //A fighter who is already closer than the minimum distance only can't get any closer
    static bool IsTooClose(Vector3 step, Vector3 toEnemy, float minDistance)
    {
        return (toEnemy - step).magnitude < Mathf.Min(toEnemy.magnitude, minDistance - tiny);
    }

    //Get knocked back along the ground
    public void Push(Vector3 movement)
    {
        movement.y = 0;
        MoveTo(body.position + movement);
    }

    void MoveTo(Vector3 position)
    {
        Target = arena.ClampToArena(position);
        moving = true;
    }

    //Smoothly move towards the target and, if near the target, stop moving
    public void Move()
    {
        if (!moving) return;

        body.position = Vector3.Lerp(body.position, Target, stats.GetStepSpeed() * Time.deltaTime);
        if ((body.position - Target).magnitude < 0.1f) moving = false;
    }

    //Smoothly turn towards a point
    public void LookTowards(Vector3 point)
    {
        look = Vector3.Lerp(look, point, stats.GetLookSpeed() * Time.deltaTime);
        look.y = body.position.y;
        body.LookAt(look);
    }

    //Choose which way to fall, backwards from the way the fighter is facing
    public void StartFall()
    {
        fallenRotation = Quaternion.Euler(body.rotation.eulerAngles + Vector3.right * -90);
    }

    public void Fall()
    {
        body.rotation = Quaternion.Lerp(body.rotation, fallenRotation, Time.deltaTime);
    }
}
