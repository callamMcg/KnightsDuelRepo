using UnityEngine;
using UnityEngine.VFX;

public class Sword2 : CollisionManager
{
    [SerializeField] VisualEffect sparks;
    [SerializeField] VisualEffect blood;
    [SerializeField] VisualEffect wood;
    [SerializeField] VisualEffect steel;
    public SwordController controller;
    private Vector3 forceDirection;
    public void SetForceDirection(Vector3 direction) { forceDirection = direction; }

    //Speed of the blade's tip (m/s) that deals the stance's damage unmodified
    [SerializeField] float normalTipSpeed = 5f;
    private Vector3 lastTipPos;
    private float tipSpeed;

    private Vector3 GetTipPos() { return transform.position + transform.up * 1.5f; }

    //Measure how fast the blade moved this frame, after the limbs have been rotated
    private void LateUpdate()
    {
        Vector3 tipPos = GetTipPos();
        if (Time.deltaTime > 0)
            tipSpeed = (tipPos - lastTipPos).magnitude / Time.deltaTime;
        lastTipPos = tipPos;
    }

    //Slow touches deal half damage, fast swings deal up to double
    public float GetDamage() 
    {
        float s = Mathf.Clamp(tipSpeed / normalTipSpeed, 0.5f, 2);
        return damage * s; 
    }

    public Vector3 GetForceDirection()
    {
        return transform.rotation * forceDirection;
    }

    public void SetDamage(float newDamage) { damage = newDamage; }
    private float damage;

    void Start() 
    { 
        collisionType = collisionTypes.sword; 
        lastTipPos = GetTipPos();
        sparks.SetBool("Start", false);
        blood.SetBool("Start", false);
        wood.SetBool("Start", false);
        steel.SetBool("Start", false);
    }

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        controller.Rebound(hit.contacts[0].normal, otherManager.coefficiency, otherManager.reboundTimer, true, false);

        switch (otherManager.collisionType)
        {
            case collisionTypes.sword:
                sparks.transform.position = hit.contacts[0].point;
                sparks.transform.rotation = Quaternion.Euler(transform.rotation * forceDirection);
                sparks.SetBool("Start", true);
                controller.Ting();
                break;
            case collisionTypes.shield:
                wood.transform.position = hit.contacts[0].point;
                wood.transform.rotation = Quaternion.Euler(transform.rotation * forceDirection);
                wood.SetBool("Start", true);
                controller.Clud();
                break;
            case collisionTypes.limb:
                blood.transform.position = hit.contacts[0].point;
                blood.transform.rotation = Quaternion.Euler(transform.rotation * -forceDirection);
                if(hit.gameObject.GetComponent<BodyPart>().IsExposed())
                    blood.SetBool("Start", true);
                break;
            case collisionTypes.armour:
                steel.transform.position = hit.contacts[0].point;
                steel.transform.rotation = Quaternion.Euler(transform.rotation * forceDirection);
                steel.SetBool("Start", true);
                controller.Clud();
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
        blood.SetBool("Start", false);
        wood.SetBool("Start", false);
        steel.SetBool("Start", false);
    }

}
