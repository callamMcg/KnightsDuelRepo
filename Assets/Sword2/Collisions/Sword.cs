using UnityEngine;
using UnityEngine.VFX;

public class Sword2 : CollisionManager
{
    [SerializeField] VisualEffect sparks;
    public SwordController controller;
    private Vector3 forceDirection;
    public void SetForceDirection(Vector3 direction) { forceDirection = direction; }

    public float GetDamage() { return damage; }
    public void SetDamage(float newDamage) { damage = newDamage; }
    private float damage;

    void Start() { collisionType = collisionTypes.sword; reboundTimer = 0.05f; sparks.SetBool("Start", false);}

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        if (otherManager.FriendlyFire(controller)) return;
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, true, false);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                sparks.transform.position = hit.contacts[0].point;
                sparks.SetBool("Start", true);
                break;
            case collisionTypes.shield:
                Debug.Log("shield");
                break;
            case collisionTypes.limb:
                Debug.Log("limb");
                break;
            default:
                break;
        }
    }

    public override void HandleCollisionStay(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        if (otherManager.FriendlyFire(controller)) return;
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency/2, otherManager.reboundTimer, true, false);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                break;
            case collisionTypes.shield:
                break;
            case collisionTypes.limb:
                break;
            default:
                break;
        }
    }

    public override void HandleCollisionExit(Collision hit)
    {
        sparks.SetBool("Start", false);
    }

    public override bool FriendlyFire(SwordController attacker) { return false; }
}
