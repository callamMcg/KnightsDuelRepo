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

    [SerializeField] GameObject[] mainBtn;
    [SerializeField] GameObject[] eventsBtn;


    //Differrent Camera Positions
    [SerializeField] Transform startPos;
    [SerializeField] Transform mainPos;
    [SerializeField] Transform eventsPos;

    //Next Camera Position
    Transform targetPos;

    //Camera Speeds
    [SerializeField] float rotationSpeed = 5;
    [SerializeField] float moveSpeed = 5;

    bool show = true;
    //Menu State Machine
    enum Menus
    {
        start, main, events
    }
    Menus menu;

    //Buttons in current menu
    private GameObject[] buttons;
    //Current Highlighted Button
    private int button;

    //Declare the initial Values and assign the action inputs
    void Start()
    {
        menu = Menus.start;
        targetPos = transform;

        navigate = actions.FindActionMap("UI").FindAction("Navigate");
        submit = actions.FindActionMap("UI").FindAction("Submit");
        cancel = actions.FindActionMap("UI").FindAction("Cancel");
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
        
        if((transform.position - targetPos.position).magnitude > 0.1f)
        {
            transform.position = Vector3.Slerp(transform.position, targetPos.position, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetPos.rotation, rotationSpeed * Time.deltaTime);
        }
        else if(!show)
        {
            ShowMenu();
        }
    }

    void Submit()
    {
        if (menu == Menus.start)

            ChangeMenu(Menus.main);
        else
            ChangeMenu(Menus.start);

    }

    void ChangeMenu(Menus newMenu)
    {
        menu = newMenu;

        start.SetActive(false);
        main.SetActive(false);
        events.SetActive(false);

        switch (menu)
        {
            case Menus.start:
                MoveTo(menu);
                break;
            case Menus.main:
                MoveTo(menu);
                break;
            case Menus.events:
                MoveTo(menu);
                break;
            default:
                Debug.LogError("No Menu");
                ChangeMenu(Menus.start);
                break;
        }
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
                buttons = mainBtn;
                button = 0;
                Debug.Log(buttons[button]);
                break;
            case Menus.events:
                events.SetActive(true);
                break;
            default:
                break;
        }
    }


    void MoveTo(Menus newMenu)
    {
        show = false;
        switch (newMenu)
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
            default:
                Debug.LogError("No Menu");
                break;
        }
    }

    void Navigate(Vector2 direction)
    {

    }
}
