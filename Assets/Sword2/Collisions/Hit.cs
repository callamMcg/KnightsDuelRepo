using UnityEngine;
using UnityEngine.VFX;
using System.Collections;

public abstract class Hit : CollisionManager
{
    [SerializeField] VisualEffect blood;
    public SwordController controller;
    [SerializeField] GameObject joint;
    [SerializeField] float maxHealth;
    [SerializeField] float maxArmour;
    public Rigidbody armourRb;
    private bool severed = false;
    private float health;
    private float armour;

    private Rigidbody rb;

    void Start() 
    { 
        collisionType = collisionTypes.limb; 
        reboundTimer = 0.025f; blood.SetBool("Start", false); 
        rb = joint.GetComponent<Rigidbody>();
        health = maxHealth;
        armour = maxArmour;
    }

    public float GetHealth() { return health; }
    public float GetArmourPercent() { return armour * 100 / maxArmour; }

    public abstract void HandleHit(Collision hit);
    public abstract void DamageArmour();

    public override bool FriendlyFire(SwordController attacker) { return true; }

    public override void HandleCollisionEnter(Collision hit)
    {
        CollisionManager otherManager = hit.gameObject.GetComponent<CollisionManager>();
        if(otherManager.collisionType == collisionTypes.sword)
        {
            float damage = hit.gameObject.GetComponent<Sword2>().GetDamage();
            CalculateDamage(damage);
            HandleHit(hit);
        }
    }

    public override void HandleCollisionStay(Collision hit)
    {
    }

    public override void HandleCollisionExit(Collision hit)
    {
    }

    public void Sever()
    {
        joint.transform.parent = null;
        if (rb != null) 
            rb.constraints = RigidbodyConstraints.None;
        blood.SetBool("Start", true);
        StartCoroutine(Die(10));
        severed = true;
    }

    private void CalculateDamage(float damage)
    {
        if (armour - damage < 0)
        {
            damage -= armour;
            armour = 0;
            DamageArmour();
            //armourRb.constraints = RigidbodyConstraints.None;
            if (health - damage < 0)
            {
                health = 0;
                controller.TakeDamage(damage * 2);
            }
            else
            {
                controller.TakeDamage(damage);
                health -= damage;
            }
        }
        else
        {
            armour -= damage;
            controller.TakeDamage(damage * (armour / maxArmour));
        }
    }

    IEnumerator Die(float delay)
    {
        blood.SetBool("Start", true);
        controller.SetState(SwordController.States.dead);
        yield return new WaitForSeconds(delay);
        blood.SetBool("Start", false);
    }
}