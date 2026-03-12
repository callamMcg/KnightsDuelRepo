using UnityEngine;

public class GateMovement : MonoBehaviour
{
    //Differrent Camera Positions
    [SerializeField] Transform upPos;
    [SerializeField] Transform downPos;
    [SerializeField] float speed;
    Transform targetPos;

    public void MoveUp()
    {
        targetPos = upPos;
    }

    public void MoveDown() 
    {
        targetPos = downPos;
    }

    void Update()
    {
        if (targetPos != null)
        {
            if ((transform.position - targetPos.position).magnitude > 0.2f)
            {
                transform.position = Vector3.Slerp(transform.position, targetPos.position, speed * Time.deltaTime);
            }
        }
    }
}
