using UnityEngine;
using UnityEngine.VFX;

public class Sword2 : CollisionManager
{
    [SerializeField] VisualEffect sparks;
    public SwordController controller;
    private Vector3 forceDirection;
    public void SetForceDirection(Vector3 direction) { forceDirection = direction; }
    private Vector3 earlyPos;
    private Vector3 latePos;

    private void EarlyUpdate()
    {
        earlyPos = transform.position + transform.up * 1.5f;
    }

    private void LateUpdate()
    {
        latePos = transform.position + transform.up * 1.5f;
    }


    public float GetDamage() 
    {
        //float s = (earlyPos - latePos).magnitude;
        //Debug.Log(s);
        return damage; 
    }
    public Vector3 GetForceDirection()
    {
        return transform.rotation * forceDirection;
    }

    public void SetDamage(float newDamage) { damage = newDamage; }
    private float damage;

    void Start() { collisionType = collisionTypes.sword; reboundTimer = 0.05f; sparks.SetBool("Start", false);}

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, true, false);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                sparks.transform.position = hit.contacts[0].point;
                sparks.SetBool("Start", true);
                break;
            case collisionTypes.shield:
                break;
            case collisionTypes.limb:
                break;
            case collisionTypes.armour:
                break;
            default:
                break;
        }
    }

    public override void HandleCollisionStay(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency * 3, otherManager.reboundTimer, true, false);

    }

    public override void HandleCollisionExit(Collision hit)
    {
        sparks.SetBool("Start", false);
    }

}
