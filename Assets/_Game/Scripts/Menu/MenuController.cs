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

    //The first button of each menu
    [SerializeField] ButtonBehaviour mainBtn;
    [SerializeField] ButtonBehaviour eventsBtn;
    [SerializeField] ButtonBehaviour optionsBtn;

    //Is the menu shown
    bool show = true;

    //Differrent Camera Transforms
    [SerializeField] Transform startPos;
    [SerializeField] Transform mainPos;
    [SerializeField] Transform eventsPos;
    [SerializeField] Transform optionsPos;
    [SerializeField] Transform kneelPos;

    //Next Camera Position
    Transform targetPos;

    //Camera limits
    float startingHeight;
    float startingX;
    [SerializeField] float posMargin;
    [SerializeField] float rotMargin;
    
    //Camera Speeds
    [SerializeField] float rotationSpeed = 5;
    [SerializeField] float moveSpeed = 5;

    //Level that will open
    private string levelToOpen;
    public string GetLevel() { return levelToOpen; }
    public void SetLevel(string level) { levelToOpen = level; }
    
    //Menu State Machine
    public enum Menus
    {
        start, main, events, options, kneel
    }
    Menus menu;

    //The currently selected button
    private ButtonBehaviour button;

    // Returns true if the difference between the vectors is smaller than the given distance
    bool CloseVectors(Vector3 first, Vector3 second, float distance) { return (first - second).magnitude < distance; }

    /* START
     * 1 - set starting values
     * 2 - assign controller inputs to actions
     * 3 - change to the starting menu
     */
    void Start()
    {
        //1
        targetPos = transform;
        startingHeight = transform.position.y;
        startingX = transform.position.x;
        //2
        navigate = actions.FindActionMap("UI").FindAction("Navigate");
        submit = actions.FindActionMap("UI").FindAction("Submit");
        cancel = actions.FindActionMap("UI").FindAction("Cancel");
        //3
        ChangeMenu(Menus.start);
    }

    /* UPDATE
     * 1 - perform action if an input was pressed
     * 2 - if the camera isnt close to the target, move
     * 3 - else show menu
     * 
     */
    void Update()
    {
        //1
        if (submit.WasPressedThisFrame())
            Submit();
        if (navigate.WasPressedThisFrame())
            Navigate(navigate.ReadValue<Vector2>());

        //2
        if (!CloseVectors(transform.position, targetPos.position, posMargin) || !CloseVectors(transform.rotation.eulerAngles, targetPos.rotation.eulerAngles, rotMargin))
            Move();
        //3
        else if (!show)
            ShowMenu();
    }

    /* MOVE
     * 1 - calculate the new position
     * 2 - limit the y and the x
     * 3 - update the position
     * 4 - rotate towards the rotation
     */
    void Move()
    {
        //2
        Vector3 newPos = Vector3.Slerp(transform.position, targetPos.position, moveSpeed * Time.deltaTime);
        
        //2
        float y = newPos.y;
        y = Mathf.Clamp(y, 1, startingHeight);
        float x = transform.position.x;
        
        //3
        transform.position = new Vector3(x, y, newPos.z);
        
        //4
        transform.rotation = Quaternion.Slerp(transform.rotation, targetPos.rotation, rotationSpeed * Time.deltaTime);
    }

    /* SUBMIT
     * 1 - If in the start menu, move to the main
     * 2 - else click the current button
     */
    void Submit()
    {
        //1
        if (menu == Menus.start)
            ChangeMenu(Menus.main);
        //2
        else if (button != null)
            button.Clicked();

    }

    /* CHANGE MENU
     * 1 - set the menu state machine
     * 2 - set show to false and hide all the menus
     * 3 - set the target position depending on the menu
     */
    public void ChangeMenu(Menus newMenu)
    {
        //1
        menu = newMenu;
        
        //2
        show = false;
        start.SetActive(false);
        main.SetActive(false);
        events.SetActive(false);
        options.SetActive(false);

        //3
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
    }

    /* SHOW MENU
     * 1 - set show to true
     * 2 - depending on the menu, set one of the menus visibility to true
     */
    void ShowMenu()
    {
        //1
        show = true;
        
        //2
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

    /* NAVIGATE
     * 1 - change the buttons state to passive
     * 2 - get the new button
     * 3 - update the new buttons state to selected
     */
    void Navigate(Vector2 direction)
    {
        if(button == null)
            return;
        
        if(button.GetNextBtn(direction) != null)
        {
            //1
            button.ChangeState(ButtonBehaviour.BtnStates.passive);
            //2
            button = button.GetNextBtn(direction);
            //3
            button.ChangeState(ButtonBehaviour.BtnStates.selected);
        }
    }
}
