using UnityEngine;

public class Shield : CollisionManager
{
    [SerializeField] SwordController controller;
    [SerializeField] float shieldStr = 1;

    void Start() { collisionType = collisionTypes.shield; reboundTimer = 0.08f; }

    public override bool FriendlyFire(SwordController attacker) { return attacker == controller; }

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency/shieldStr, otherManager.reboundTimer, false, true);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                Debug.Log("Sword");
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
    }
}

