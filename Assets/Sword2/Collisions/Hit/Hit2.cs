using UnityEngine;

public abstract class Hit2 : CollisionManager
{
    public SwordController controller;

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        if (otherManager != null)
        {
            if (otherManager.collisionType == collisionTypes.sword)
            {
                Sword2 sword =  hit.gameObject.GetComponent<Sword2>();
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

    public abstract void HandleHit(Sword2 sword);

}
