using UnityEngine;

//Moves and turns the whole body of a fighter
public class FighterMovement
{
    private readonly Transform body;
    private readonly SwordFighterStats stats;
    private readonly SwordGameMode arena;

    private Vector3 targetPosition;
    private bool moving;
    private Vector3 look;
    private Quaternion fallenRotation;

    public FighterMovement(Transform fighterBody, SwordFighterStats fighterStats, SwordGameMode gameMode)
    {
        body = fighterBody;
        stats = fighterStats;
        arena = gameMode;
        targetPosition = body.position;
    }

    //Step in the direction of the input, relative to the way the fighter is facing. Steps can't go closer to the enemy than the minimum distance
    public void Step(Vector2 direction, Vector3 enemyPosition, float minDistance)
    {
        Vector2 step = direction * stats.GetStepDistance();
        if ((targetPosition - enemyPosition).magnitude < minDistance)
            step.y = Mathf.Clamp(step.y, -stats.GetStepDistance(), 0);
        MoveTo(body.position + body.forward * step.y + body.right * step.x);
    }

    //Get knocked back along the ground
    public void Push(Vector3 movement)
    {
        movement.y = 0;
        MoveTo(body.position + movement);
    }

    void MoveTo(Vector3 position)
    {
        targetPosition = arena.ClampToArena(position);
        moving = true;
    }

    //Smoothly move towards the target and, if near the target, stop moving
    public void Move()
    {
        if (!moving) return;

        body.position = Vector3.Lerp(body.position, targetPosition, stats.GetStepSpeed() * Time.deltaTime);
        if ((body.position - targetPosition).magnitude < 0.1f) moving = false;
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
