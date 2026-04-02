using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] SwordController player1;
    [SerializeField] SwordController player2;
    [SerializeField] GameObject King;

    void Start()
    {
        //if(player1 != null)
        //{
        //    if(player2 != null)
        //    {
        //        player1.SetFocus(player2.gameObject);
        //        player2.SetFocus(player1.gameObject);
        //    }
        //    else 
        //        player1.SetFocus(King);
        //}
    }

    public void SetFocusOnKing(SwordController player)
    {
        if(player == player1)
            player1.SetFocus(King);
        else
            player2.SetFocus(King);
    }
}
