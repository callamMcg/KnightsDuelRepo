using UnityEngine;
using UnityEngine.VFX;

public class Hitable : MonoBehaviour
{
    [SerializeField] float maxHealth = 10;
    [SerializeField] float damageThreshold = 10;
    [SerializeField] Transform joint;
    [SerializeField] VisualEffect blood;

    Rigidbody rb;

    void OnEnable()
    {
        rb = joint.GetComponent<Rigidbody>();
        blood.SetBool("Start", false);
    }

    public bool Hit(Vector3 force)
    {
        float damage = force.magnitude;
        maxHealth -= damage;
        if (maxHealth < 0)
            return Break(force);
        if (damageThreshold < damage)
            return true;

        return false;
    }

    bool Break(Vector3 force) 
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(force);
        joint.parent = null;
        blood.SetBool("Start", true);
        return true;
    }
}
