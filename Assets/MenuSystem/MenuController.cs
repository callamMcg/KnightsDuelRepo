using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public InputActionAsset actions;
    private InputAction navigate;
    private InputAction submit;
    private InputAction cancel;

    [SerializeField] GameObject start;
    [SerializeField] GameObject main;
    [SerializeField] GameObject events;


    enum Menus
    {
        start, main, events
    }
    Menus menu;

    private GameObject[][] buttons;
    private GameObject button;

    void Start()
    {
        menu = Menus.start;

        navigate = actions.FindActionMap("UI").FindAction("Navigate");
        submit = actions.FindActionMap("UI").FindAction("Submit");
        cancel = actions.FindActionMap("UI").FindAction("Cancel");
    }

    void Update()
    {
        if (submit.WasPressedThisFrame())
        {
            if (menu == Menus.start)
                ChangeMenu(Menus.main);
            else
                Debug.Log(button);
        }

        if (navigate.WasPressedThisFrame())
        {
            Navigate(navigate.ReadValue<Vector2>().y);
        }
    }

    void ChangeMenu(Menus newMenu)
    {
        menu = newMenu;
        Debug.Log(newMenu);
        start.SetActive(false);
        main.SetActive(false);
        events.SetActive(false);

        switch (menu)
        {
            case Menus.start:
                start.SetActive(true);
                break;
            case Menus.main:
                main.SetActive(true);
                break;
            case Menus.events:
                events.SetActive(true); 
                break;
            default:
                Debug.LogError("No Menu");
                ChangeMenu(Menus.start);
                break;
        }
    }

    void Navigate(float direction)
    {

    }
}
