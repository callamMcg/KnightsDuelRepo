using UnityEngine;
using UnityEngine.VFX;

public class HitLimb : Hitable
{
    public float maxArmour;
    [SerializeField] VisualEffect blood;

    private Renderer renderer;
    private float health;
    public float armour;

    void Awake()
    {
        health = maxHealth;
        blood.SetBool("Start", false);
        renderer = GetComponent<Renderer>();
        armour = maxArmour;
    }

    public override Vector3 Hit(Vector3 force)
    {
        float damage = force.magnitude;

        if(armour < 0)
        {
            health -= damage;
            armour = 0;
        }
        else
            armour -= damage;

        player.TakeDamage((damage) / (armour / maxArmour));

        if (health < 0)
        {
            Break(force);
            return -force * 0.2f;
        }

        return -force;
    }

    public override bool Break(Vector3 force)
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(force);
        joint.parent = null;
        blood.SetBool("Start", true);
        player.TakeDamage(10000);
        return true;
    }

}
