using UnityEngine;

public class Shield : CollisionManager
{
    [SerializeField] SwordController controller;
    [SerializeField] float shieldStr = 1;

    void Start() { collisionType = collisionTypes.shield; reboundTimer = 0.08f; }


    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency/shieldStr, otherManager.reboundTimer, false, true);
    }

    public override void HandleCollisionStay(Collision hit)
    {
    }

    public override void HandleCollisionExit(Collision hit)
    {
    }
}

