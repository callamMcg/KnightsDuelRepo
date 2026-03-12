using UnityEngine;

public class GateMovement : MonoBehaviour
{
    //Different positions
    [SerializeField] Transform upPos;
    [SerializeField] Transform downPos;
    //Speed of movement
    [SerializeField] float speed;
    
    Transform targetPos;

    //Set target position to the up position
    public void MoveUp()
    {
        targetPos = upPos;
    }

    //Set target position to the down position
    public void MoveDown() 
    {
        targetPos = downPos;
    }

    //If not near the target position, move towards the target position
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
