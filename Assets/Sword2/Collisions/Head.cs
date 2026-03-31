using UnityEngine;

public class Head : Hit
{
    public override void HandleHit(Collision hit)
    {
        if (GetHealth() <= 0)
            Sever();
    }
}