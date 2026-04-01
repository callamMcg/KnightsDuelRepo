using UnityEngine;

public abstract class CollisionManager : MonoBehaviour
{
    //State Machine to handle collision types
    public enum collisionTypes
    {
        sword, shield, limb
    }
    public collisionTypes collisionType;

    //Collision Variables
    public float coefficiency = 0;
    public float reboundTimer = 0;

    //Abstract functions to handle collisions
    public abstract void HandleCollisionEnter(Collision hit);
    public abstract void HandleCollisionStay(Collision hit);
    public abstract void HandleCollisionExit(Collision hit);

    public abstract bool FriendlyFire(SwordController attacker);

    private CollisionManager hit;

    private void OnCollisionStay(Collision collision)
    {
        if(hit != null)
        {
            if (hit.gameObject == collision.gameObject)
                HandleCollisionStay(collision);
        }
    }
    private void OnCollisionEnter(Collision collision) 
    {
        hit = collision.gameObject.GetComponent<CollisionManager>();
        if (hit != null)
            HandleCollisionEnter(collision); 
    }
    private void OnCollisionExit(Collision collision)
    {
        HandleCollisionExit(collision);
    }
}
