using UnityEngine;

public class Hitable : MonoBehaviour
{
    [SerializeField] float maxHealth = 10;
    [SerializeField] Transform joint;

    Rigidbody rb;

    void Awake()
    {
        rb = joint.GetComponent<Rigidbody>();
    }

    public bool Hit(float damage)
    {
        maxHealth -= damage;
        if (maxHealth < 0)
            return true;
        else return false;
    }

    public void Break() 
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(transform.up * 5 + transform.forward * -5);
        joint.parent = null;
    }
}
