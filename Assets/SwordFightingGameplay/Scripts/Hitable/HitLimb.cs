using UnityEngine;
using UnityEngine.VFX;

public class HitLimb : Hitable
{
    public float maxArmour;
    [SerializeField] VisualEffect blood;

    private Renderer renderer;
    public float health;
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
        player.TakeDamage((damage) * (1 - (armour / maxArmour)));

        if (armour == 0)
        {
            health -= damage;
            armour = 0;
        }
        else
            armour -= damage;
        armour = Mathf.Clamp(armour, 0, maxArmour);

        if (health < 0)
        {
            Debug.Log("Fall");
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
        player.TakeDamage(500);
        return true;
    }

}
