using UnityEngine;
using UnityEngine.UI;

public class SwordUI : MonoBehaviour
{
    //UI components
    [SerializeField] GameObject healthUI;
    [SerializeField] GameObject staminaUI;
    [SerializeField] GameObject helmUI;
    [SerializeField] GameObject brestUI;
    [SerializeField] GameObject leftBracerUI;
    [SerializeField] GameObject leftShoulderUI;
    [SerializeField] GameObject rightBracerUI;
    [SerializeField] GameObject rightShoulderUI;
    [SerializeField] GameObject staminaSignalUI;
    [SerializeField] GameObject winUI;
    [SerializeField] GameObject loseUI;
    [SerializeField] GameObject getReadyUI;

    //Controller
    SwordController controller;

    //Screen State Machine
    public enum Screens
    {
        game, none, win, lose
    }

    //Get Controller
    private void Awake()
    {
        controller = GetComponent<SwordController>();
        SetUI(Screens.game);
    }

    //Update each UI using the values in the controller
    void Update()
    {
        float sta = controller.GetStamina();
        staminaUI.GetComponent<Slider>().value = sta;
        healthUI.GetComponent<Slider>().value = controller.GetHealth();
        helmUI.GetComponent<Slider>().value = controller.GetHelm();
        brestUI.GetComponent<Slider>().value = controller.GetBrest();
        leftBracerUI.GetComponent<Slider>().value = controller.GetLeftBracer();
        leftShoulderUI.GetComponent<Slider>().value = controller.GetLeftShoulder();
        rightBracerUI.GetComponent<Slider>().value = controller.GetRightBracer();
        rightShoulderUI.GetComponent<Slider>().value = controller.GetRightShoulder();
        SignalStamina(sta);

        if(controller.GetHealth() <= 0)
            SetUI(Screens.lose);

        if(!controller.sheathed)
            getReadyUI.SetActive(false);
    }

    float alpha = 0;
    void SignalStamina(float sta)
    {
        
        float alphaTarget;

        if (sta == 0)
            alphaTarget = 0.6f;
        else if (sta < 10)
            alphaTarget = 0.4f;
        else if (sta < 20)
            alphaTarget = 0.25f;
        else if (sta < 30)
            alphaTarget = 0.15f;
        else if (sta < 35)
            alphaTarget = 0.05f;
        else
            alphaTarget = 0;

        alpha = Mathf.Lerp(alpha, alphaTarget, Time.deltaTime);

        Color newColor = staminaSignalUI.GetComponent<Image>().color;
        newColor.a = alpha;
        staminaSignalUI.GetComponent<Image>().color = newColor;

    }

    /* SET UI
     * 1 - Remove all UI
     * 2 - Depending on the new screen enable UI screen(s)
     */
    public void SetUI(Screens newScreen)
    {
        //1
        healthUI.SetActive(false);
        staminaUI.SetActive(false);
        helmUI.SetActive(false);
        brestUI.SetActive(false);
        leftBracerUI.SetActive(false);
        leftShoulderUI.SetActive(false);
        rightBracerUI.SetActive(false);
        rightShoulderUI.SetActive(false);
        winUI.SetActive(false);
        loseUI.SetActive(false);

        //2
        switch (newScreen)
        {
            case Screens.win:
                winUI.SetActive(true);
                break;
            case Screens.lose:
                loseUI.SetActive(true);
                break;
            case Screens.game:
                healthUI.SetActive(true);
                staminaUI.SetActive(true);
                helmUI.SetActive(true);
                brestUI.SetActive(true);
                leftBracerUI.SetActive(true);
                leftShoulderUI.SetActive(true);
                rightBracerUI.SetActive(true);
                rightShoulderUI.SetActive(true);
                break;
            default:
                break;
        }
    }
}
