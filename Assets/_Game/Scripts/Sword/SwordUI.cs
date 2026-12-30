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

    //Sliders and images of the UI components, so they are only looked up once
    Slider healthSlider;
    Slider staminaSlider;
    Slider helmSlider;
    Slider brestSlider;
    Slider leftBracerSlider;
    Slider leftShoulderSlider;
    Slider rightBracerSlider;
    Slider rightShoulderSlider;
    Image staminaSignal;

    //Controller
    SwordController controller;

    //Screen State Machine
    public enum Screens
    {
        game, none, win, lose
    }

    //Get Controller and UI components
    private void Awake()
    {
        controller = GetComponent<SwordController>();
        healthSlider = healthUI.GetComponent<Slider>();
        staminaSlider = staminaUI.GetComponent<Slider>();
        helmSlider = helmUI.GetComponent<Slider>();
        brestSlider = brestUI.GetComponent<Slider>();
        leftBracerSlider = leftBracerUI.GetComponent<Slider>();
        leftShoulderSlider = leftShoulderUI.GetComponent<Slider>();
        rightBracerSlider = rightBracerUI.GetComponent<Slider>();
        rightShoulderSlider = rightShoulderUI.GetComponent<Slider>();
        staminaSignal = staminaSignalUI.GetComponent<Image>();
        SetUI(Screens.game);
    }

    //Show the starting values, then only update them when something changes
    void Start()
    {
        controller.Health.Changed += ShowHealth;
        controller.Stamina.Changed += ShowStamina;
        controller.Hit += OnHit;
        controller.WeaponDrawn += HideGetReady;
        controller.StateChanged += OnStateChanged;

        ShowHealth();
        ShowStamina();
        ShowArmour();
    }

    void ShowHealth() { healthSlider.value = controller.Health.Percent; }
    void ShowStamina() { staminaSlider.value = controller.Stamina.Percent; }

    void ShowArmour()
    {
        helmSlider.value = controller.GetHelm();
        brestSlider.value = controller.GetBrest();
        leftBracerSlider.value = controller.GetLeftBracer();
        leftShoulderSlider.value = controller.GetLeftShoulder();
        rightBracerSlider.value = controller.GetRightBracer();
        rightShoulderSlider.value = controller.GetRightShoulder();
    }

    void OnHit(int UIIndex)
    {
        ShowArmour();
        StartCoroutine(SignalHit(UIIndex));
    }

    void HideGetReady() { getReadyUI.SetActive(false); }

    void OnStateChanged(SwordController.States state)
    {
        if (state == SwordController.States.dead)
            SetUI(Screens.lose);
    }

    //Fade the stamina warning
    void Update()
    {
        SignalStamina(controller.Stamina.Percent);
    }

    float alphaSta = 0;
    float alphaHP = 0;

    IEnumerator SignalHit(int index)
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

        Color newColor = staminaSignal.color;
        newColor.a = alphaHP;
        staminaSignal.color = newColor;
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
