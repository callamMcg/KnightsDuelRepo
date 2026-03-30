using UnityEngine;
using UnityEngine.SceneManagement;

public class SwordMode: MonoBehaviour
{
    [SerializeField] SwordFightingController player1;
    [SerializeField] SwordFightingController player2;
    SwordFightingController winner;
    SwordFightingController loser;

    bool end = false;
    float endTimer = 0;

    public void EndGame(SwordFightingController survivor)
    {
        player1.StopControl();
        player2.StopControl();
        end = true;
        endTimer = 1;

        if (player1 == survivor)
        {
            winner = player1;
            loser = player2;
        }
        else
        {
            winner = player2;
            loser = player1;
        }

        winner.SetUI(SwordFightingController.Screens.win);
        loser.SetUI(SwordFightingController.Screens.lose);
        loser.End(false);
    }

    private void Update()
    {
        if (end)
            endTimer -= Time.deltaTime;

        if(endTimer < 0)
        {
            winner.End(true);

            if (endTimer < -3)
                SceneManager.LoadScene("Menu");
        }
    }
}
