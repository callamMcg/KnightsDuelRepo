using UnityEngine;

public abstract class HitBox : CollisionManager
{
    public SwordController controller;

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        if (otherManager != null)
        {
            if (otherManager.collisionType == collisionTypes.sword)
            {
                Sword sword =  hit.gameObject.GetComponent<Sword>();
                controller.StartShake();
                HandleHit(sword);
            }
        }
    }

    
    public override void HandleCollisionStay(Collision hit)
    {
    }

    public override void HandleCollisionExit(Collision hit)
    {
    }

    public abstract void HandleHit(Sword sword);

}
