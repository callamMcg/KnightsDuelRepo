using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    //Controller Inputs
    public InputActionAsset actions;
    private InputAction navigate;
    private InputAction submit;
    private InputAction cancel;

    //Different Menu Objects
    [SerializeField] GameObject start;
    [SerializeField] GameObject main;
    [SerializeField] GameObject events;
    [SerializeField] GameObject options;
    [SerializeField] GameObject kneel;

    [SerializeField] ButtonBehaviour mainBtn;
    [SerializeField] ButtonBehaviour eventsBtn;
    [SerializeField] ButtonBehaviour optionsBtn;


    //Differrent Camera Positions
    [SerializeField] Transform startPos;
    [SerializeField] Transform mainPos;
    [SerializeField] Transform eventsPos;
    [SerializeField] Transform optionsPos;
    [SerializeField] Transform kneelPos;

    //Next Camera Position
    Transform targetPos;
    float startingHeight;
    float startingX;

    [SerializeField] float posMargin;
    [SerializeField] float rotMargin;

    //Camera Speeds
    [SerializeField] float rotationSpeed = 5;
    [SerializeField] float moveSpeed = 5;

    bool show = true;
    //Menu State Machine
    public enum Menus
    {
        start, main, events, options, kneel
    }
    Menus menu;

    //Buttons in current menu
    private ButtonBehaviour button;

    //Declare the initial Values and assign the action inputs
    void Start()
    {
        menu = Menus.start;
        targetPos = transform;
        startingHeight = transform.position.y;
        startingX = transform.position.x;

        navigate = actions.FindActionMap("UI").FindAction("Navigate");
        submit = actions.FindActionMap("UI").FindAction("Submit");
        cancel = actions.FindActionMap("UI").FindAction("Cancel");

        ChangeMenu(Menus.start);
    }

    //Perform action if an input is registered and move camera if not on the target
    void Update()
    {
        if (submit.WasPressedThisFrame())
        {
            Submit();
        }

        if (navigate.WasPressedThisFrame())
        {
            Navigate(navigate.ReadValue<Vector2>());
        }
        
        if(!CloseVectors(transform.position, targetPos.position, posMargin) || !CloseVectors(transform.rotation.eulerAngles, targetPos.rotation.eulerAngles, rotMargin))
        {
            Vector3 newPos = Vector3.Slerp(transform.position, targetPos.position, moveSpeed * Time.deltaTime);

            float y = newPos.y;
            y = Mathf.Clamp(y, 1, startingHeight);
            float x = transform.position.x;
            transform.position = new Vector3(x, y, newPos.z);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetPos.rotation, rotationSpeed * Time.deltaTime);
        }
        else if(!show)
        {
            ShowMenu();
        }
    }

    private string levelToOpen;
    public string GetLevel() { return levelToOpen; }
    public void SetLevel(string level)
    {
        levelToOpen = level;
    }

    bool CloseVectors(Vector3 first, Vector3 second, float distance)
    {
        return (first - second).magnitude < distance;
    }

    void Submit()
    {
        if (menu == Menus.start)
            ChangeMenu(Menus.main);
        else
            button.Clicked();

    }

    public void ChangeMenu(Menus newMenu)
    {
        menu = newMenu;
        show = false;
        start.SetActive(false);
        main.SetActive(false);
        events.SetActive(false);
        options.SetActive(false);

        switch (menu)
        {
            case Menus.start:
                targetPos = startPos;
                break;
            case Menus.main:
                targetPos = mainPos;
                break;
            case Menus.events:
                targetPos = eventsPos;
                break;
            case Menus.options:
                targetPos = optionsPos;
                break;
            case Menus.kneel:
                targetPos = kneelPos;
                break;
            default:
                Debug.LogError("No Menu");
                ChangeMenu(Menus.start);
                break;
        }
        Debug.Log(targetPos.position);
    }

    void ShowMenu()
    {
        show = true;
        switch (menu)
        {
            case Menus.start:
                start.SetActive(true);
                break;
            case Menus.main:
                main.SetActive(true);
                button = mainBtn;
                button.ChangeState(ButtonBehaviour.BtnStates.selected);
                break;
            case Menus.events:
                events.SetActive(true);
                button = eventsBtn;
                button.ChangeState(ButtonBehaviour.BtnStates.selected);
                break;
            case Menus.options:
                options.SetActive(true);
                button = optionsBtn;
                button.ChangeState(ButtonBehaviour.BtnStates.selected);
                break;
            case Menus.kneel:
                kneel.SetActive(true);
                break;
            default:
                break;
        }
    }

    void Navigate(Vector2 direction)
    {
        if(button.GetNextBtn(direction) != null)
        {
            button.ChangeState(ButtonBehaviour.BtnStates.passive);
            button = button.GetNextBtn(direction);
            button.ChangeState(ButtonBehaviour.BtnStates.selected);
        }
    }
}
