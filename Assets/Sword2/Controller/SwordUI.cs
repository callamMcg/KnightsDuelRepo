using UnityEngine;
using System.Collections;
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
    [SerializeField] GameObject healthSignalUI;
    [SerializeField] GameObject healthSignalUIHead;
    [SerializeField] GameObject healthSignalUILeft;
    [SerializeField] GameObject healthSignalUIRight;
    [SerializeField] GameObject healthSignalUIBody;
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

    float alphaSta = 0;
    float alphaHP = 0;

    public IEnumerator SignalHit(int index)
    {
        GameObject targetUI = healthSignalUIHead;

        switch (index)
        {
            case 0:
                targetUI = healthSignalUIHead;
                break;
            case 1:
                targetUI = healthSignalUILeft;
                break;
            case 2:
                targetUI = healthSignalUIRight;
                break;
            case 3:
                targetUI = healthSignalUIBody;
                break;
        }

        Color newColor = targetUI.GetComponent<Image>().color;
        newColor.a = 0.4f;
        targetUI.GetComponent<Image>().color = newColor;

        yield return new WaitForSeconds(0.2f);

        newColor.a = 0.15f;
        targetUI.GetComponent<Image>().color = newColor;

        yield return new WaitForSeconds(0.2f);

        newColor.a = 0f;
        targetUI.GetComponent<Image>().color = newColor;
    }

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

        alphaHP = Mathf.Lerp(alphaHP, alphaTarget, Time.deltaTime);

        Color newColor = staminaSignalUI.GetComponent<Image>().color;
        newColor.a = alphaHP;
        staminaSignalUI.GetComponent<Image>().color = newColor;
    }
    void SignalHealth(float hp)
    {
        float alphaTarget;

        if (hp == 0)
            alphaTarget = 0.6f;
        else if (hp < 10)
            alphaTarget = 0.4f;
        else if (hp < 20)
            alphaTarget = 0.25f;
        else if (hp < 30)
            alphaTarget = 0.15f;
        else if (hp < 35)
            alphaTarget = 0.05f;
        else
            alphaTarget = 0;

        alphaSta = Mathf.Lerp(alphaSta, alphaTarget, Time.deltaTime);

        Color newColor = staminaSignalUI.GetComponent<Image>().color;
        newColor.a = alphaSta;
        healthSignalUI.GetComponent<Image>().color = newColor;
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
