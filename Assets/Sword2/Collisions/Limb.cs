using UnityEngine;
using UnityEngine.VFX;
using System.Collections;

public class Limb : CollisionManager
{
    [SerializeField] VisualEffect blood;
    [SerializeField] SwordController controller;
    [SerializeField] GameObject joint;
    [SerializeField] float health;
    [SerializeField] bool right;

    private Rigidbody rb;

    void Start() { collisionType = collisionTypes.limb; reboundTimer = 0.025f; blood.SetBool("Start", false); rb = joint.GetComponent<Rigidbody>(); }

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, right, !right);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                health -= otherManager.gameObject.GetComponent<Sword2>().damage;
                if (health < 0)
                    Sever();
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
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, right, !right);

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

    private void Sever()
    {
        joint.transform.parent = null;
        rb.constraints = RigidbodyConstraints.None;
        blood.SetBool("Start", true); 
        StartCoroutine(Die(1f));
    }

    IEnumerator Die(float delay)
    {
        yield return new WaitForSeconds(delay);
        controller.SetState(SwordController.States.dead);
    }
}