using UnityEngine;
using UnityEngine.VFX;

public class Head : Hitable
{
    [SerializeField] Armour armour;
    [SerializeField] VisualEffect blood;
    //Vector3 force = Vector3.zero;
    void Awake()
    {
        blood.SetBool("Start", false);
        health = maxHealth;
    }

    public override float Hit(Vector3 force)
    {
        float damage = force.magnitude;
        health -= damage;
        if (health < 0)
        {
            Break(force);
            return 0;
        }
        if (damageThreshold < damage)
            return force.magnitude;

        return 0;
    }

    public override bool Break(Vector3 force)
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(force);
        joint.parent = null;
        blood.SetBool("Start", true);
        return true;
    }
}
