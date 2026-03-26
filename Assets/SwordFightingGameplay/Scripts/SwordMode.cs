using UnityEngine;

public class SwordMode: MonoBehaviour
{
    [SerializeField] SwordFightingController player1;
    [SerializeField] SwordFightingController player2;

    public void EndGame(SwordFightingController winner)
    {
        player1.StopControl();
        player2.StopControl();

        if (player1 == winner)
        {
            player1.SetUI(SwordFightingController.Screens.win);
            player2.SetUI(SwordFightingController.Screens.lose);
        }
        else
        {
            player2.SetUI(SwordFightingController.Screens.win);
            player1.SetUI(SwordFightingController.Screens.lose);
        }
    }
}
