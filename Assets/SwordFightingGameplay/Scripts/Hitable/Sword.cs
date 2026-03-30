using UnityEngine;
using UnityEngine.VFX;
using System.Collections;

public class Sword : MonoBehaviour
{
    private Hitable hit;
    private Sword clash;
    [SerializeField] GameObject wrist;
    [SerializeField] float standardDamage;
    [SerializeField] VisualEffect sparks;
    [SerializeField] float damageModifier = 1;
    public Vector3 forceDirection;

    [SerializeField] GameObject player;
    [SerializeField] SwordFightingController controller;

    void Awake()
    {
        sparks.SetBool("Start", false);
    }
    void OnCollisionEnter(Collision collision)
    {
        hit = collision.gameObject.GetComponent<Hitable>();
        clash = collision.gameObject.GetComponent<Sword>();

        Vector3 force = wrist.transform.TransformDirection(standardDamage * damageModifier * forceDirection * controller.GetDamageMod());
        
        if (hit != null)
        {
            Vector3 recoil = hit.Hit(force);
            if (recoil.magnitude != 0)
                controller.Recoil(recoil);
        }
        if (clash != null)
        {
            sparks.transform.position = collision.contacts[0].point;
            sparks.SetBool("Start", true);
            Vector3 recoil = -force;
            controller.Recoil(recoil);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        hit = collision.gameObject.GetComponent<Hitable>();
        clash = collision.gameObject.GetComponent<Sword>();
        Vector3 force = wrist.transform.TransformDirection(standardDamage * damageModifier * forceDirection * controller.GetDamageMod());
        if (clash != null || hit != null)
        {
            sparks.transform.position = collision.contacts[0].point;
            Vector3 recoil = -force;
            controller.Recoil(recoil);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        clash = collision.gameObject.GetComponent<Sword>();
        if (clash != null)
            sparks.SetBool("Start", false);
    }
}