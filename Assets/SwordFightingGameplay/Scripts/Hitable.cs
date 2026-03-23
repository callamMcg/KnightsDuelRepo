using UnityEngine;
using UnityEngine.VFX;

public abstract class Hitable : MonoBehaviour
{
    public float maxHealth = 10;
    public float health;
    public float damageThreshold = 10;
    public Transform joint;

    public Rigidbody rb;

    void OnEnable()
    {
        rb = joint.GetComponent<Rigidbody>();
    }

    public abstract float Hit(Vector3 force);

    //bool Hit()
    //{
    //    Debug.LogError("Root hit script");
    //    return false;
    //}

    public abstract bool Break(Vector3 force);
}
