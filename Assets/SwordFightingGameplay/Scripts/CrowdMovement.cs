using UnityEngine;

public class CrowdMovement : MonoBehaviour
{
    [SerializeField] GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookDirection = transform.position - player.transform.position;
        //transform.eulerAngles = lookDirection;
        transform.LookAt(player.transform);
    }
}
