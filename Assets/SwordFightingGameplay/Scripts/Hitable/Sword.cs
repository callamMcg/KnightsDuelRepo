using UnityEngine;
using System.Collections;

public class Sword : MonoBehaviour
{
    private Hitable hit;
    private Sword clash;
    [SerializeField] GameObject wrist;
    [SerializeField] float standardDamage;
    public float damageModifier = 1;
    public Vector3 forceDirection;

    [SerializeField] GameObject player;
    [SerializeField] SwordFightingController controller;

    void OnCollisionEnter(Collision collision)
    {
        hit = collision.gameObject.GetComponent<Hitable>();
        clash = collision.gameObject.GetComponent<Sword>();

        Vector3 force = wrist.transform.TransformDirection(standardDamage * damageModifier * forceDirection * controller.GetDamageMod());


        if(hit != null)
        {
            Vector3 recoil = hit.Hit(force);
            if (recoil.magnitude != 0)
                controller.Bounce(recoil);
        }
        if(clash != null)
        {
            Vector3 recoil = -force;
            controller.Bounce(recoil);
        }
    }
}