using UnityEngine;

public class Limb : Hit
{
    [SerializeField] bool right;

    public override void HandleHit(Collision hit)
    {
        //CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        //controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, right, !right);
        //if (GetHealth() <= 0)
        //    Sever();
    }

    public override void DamageArmour()
    {
        armourRb.constraints = RigidbodyConstraints.None;
    }
}