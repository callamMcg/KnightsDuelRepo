using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevel : MonoBehaviour
{
    //Menu Controller
    [SerializeField] MenuController controller;

    //Time elapsed before the level us loaded
    [SerializeField] float timer = 1;
    float t;
    bool timerStart = false;

    //If the timer started, reduce the timer, and load the scene when the timer runs out
    void Update()
    {
        if (timerStart)
        {
            if (t > 0)
                t -= Time.deltaTime;
            else
                SceneManager.LoadScene(controller.GetLevel());
        }
    }

    //Begin timer
    void OnEnable()
    {
        timerStart = true;
        t = timer;
    }

    //Stop timer
    void OnDisable()
    {
        timerStart = false;
    }
}
