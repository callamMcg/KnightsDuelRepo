using UnityEngine;
using System.Collections;

public class Sword : MonoBehaviour
{
    private Hitable hit;

    void OnCollisionEnter(Collision collision)
    {
        hit = collision.gameObject.GetComponent<Hitable>();
        if(hit != null)
        {
            if (hit.Hit(10))
            {
                hit.Break();
                Debug.Log("Break");
            }
        }
    }
}