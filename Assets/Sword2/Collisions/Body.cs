using UnityEngine;

public class Body : Hit
{
    public override void HandleHit(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, true, true);
    }

    public override void DamageArmour()
    {
        Debug.Log("No Body Armour");
    }
}