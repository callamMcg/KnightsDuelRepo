using UnityEngine;
using UnityEngine.VFX;

public abstract class Hitable : MonoBehaviour
{
    public float maxHealth = 10;
    public Transform joint;
    public Rigidbody rb;
    public SwordFightingController player;

    void OnEnable()
    {
        rb = joint.GetComponent<Rigidbody>();
    }

    public abstract Vector3 Hit(Vector3 force);


    public abstract bool Break(Vector3 force);
}
