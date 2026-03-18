using UnityEngine;
using System.Collections;

public class Sword : MonoBehaviour
{
    private Hitable hit;
    [SerializeField] GameObject wrist;
    [SerializeField] float standardDamage;
    public float damageModifier = 1;
    public Vector3 forceDirection;

    [SerializeField] GameObject player;
    [SerializeField] SwordFightingController controller;

    void OnCollisionEnter(Collision collision)
    {
        hit = collision.gameObject.GetComponent<Hitable>();
        Vector3 force = wrist.transform.TransformDirection(standardDamage * damageModifier * forceDirection);


        if(hit != null)
        {
            if (hit.Hit(force))
            {
                Debug.Log("Carry On");
            }
            else
            {
                Debug.Log("Bounce");
                controller.Bounce();
            }
        }
    }
}