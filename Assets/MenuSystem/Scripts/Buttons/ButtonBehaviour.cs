using UnityEngine;
using UnityEngine.UI;

public abstract class ButtonBehaviour : MonoBehaviour
{
    //Colours of button
    [SerializeField] Color passiveColour;
    [SerializeField] Color selectedColour;

    //Images of button
    [SerializeField] Sprite passiveImage;
    [SerializeField] Sprite selectedImage;

    //Neighbouring buttons
    [SerializeField] ButtonBehaviour up;
    [SerializeField] ButtonBehaviour down;
    [SerializeField] ButtonBehaviour left;
    [SerializeField] ButtonBehaviour right;

    //Background
    private Image background;

    //Get the background
    void Awake()
    {
        background = GetComponent<Image>();
    }

    void OnEnable()
    {
        ChangeState(BtnStates.passive);
    }

    //Button state machine
    public enum BtnStates
    {
        passive, selected
    }
    private BtnStates state;

    //Function to be called when the button is clicked
    public abstract void Clicked();

    //Change the background based on the state
    public void ChangeState(BtnStates newState)
    {
        state = newState;
        switch (state)
        {
            case BtnStates.passive:
                background.color = passiveColour;
                background.sprite = passiveImage;

                break;
            case BtnStates.selected:
                background.color = selectedColour;
                background.sprite = selectedImage;
                break;
            default:
                Debug.LogError("No Btn State");
                ChangeState(BtnStates.passive);
                break;
        }
    }

    /* GET NEXT BUTTON
     * 1 - get the different directions
     * 2 - calculate the size of the axis
     * 3 - using whichever axis is larger, move
     */
    public ButtonBehaviour GetNextBtn(Vector2 direction)
    {
        //1
        float x = direction.x;
        float y = direction.y;

        //2
        float xSize;
        float ySize;
        if(x < 0)
            xSize = x * -1;
        else
            xSize = x;

        if (y < 0)
            ySize = y * -1;
        else
            ySize = y;

        //3
        if (xSize > ySize)
        {
            if (x > 0)
                return right;
            else
                return left;
        }
        else
        {
            if (y > 0)
                return up;
            else
                return down;
        }
    }

}
