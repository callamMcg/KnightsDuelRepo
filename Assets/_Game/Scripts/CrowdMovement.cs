using UnityEngine;

//Someone in the crowd who watches one of the fighters
public class CrowdMovement : MonoBehaviour
{
    [SerializeField] MatchSetup match;
    [SerializeField] MatchSetup.Players watching;

    void Update()
    {
        transform.LookAt(match.GetFighter(watching).transform);
    }
}
