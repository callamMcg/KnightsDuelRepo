using UnityEngine;
using UnityEngine.UI;

public abstract class ButtonBehaviour : MonoBehaviour
{
    [SerializeField] Color passiveColour;
    [SerializeField] Color selectedColour;
    [SerializeField] Color clickedColour;


    [SerializeField] ButtonBehaviour up;
    [SerializeField] ButtonBehaviour down;
    [SerializeField] ButtonBehaviour left;
    [SerializeField] ButtonBehaviour right;

    void Awake()
    {
        background = GetComponent<Image>();
    }

    private Image background;

    public enum BtnStates
    {
        passive, selected, clicked
    }
    private BtnStates state;

    public abstract void Clicked();

    public void ChangeState(BtnStates newState)
    {
        state = newState;
        switch (state)
        {
            case BtnStates.passive:
                background.color = passiveColour;
                break;
            case BtnStates.selected:
                background.color = selectedColour;
                break;
            case BtnStates.clicked:
                background.color = clickedColour;
                break;
            default:
                Debug.LogError("No Btn State");
                ChangeState(BtnStates.passive);
                break;
        }
    }

    public ButtonBehaviour GetNextBtn(Vector2 direction)
    {
        float x = direction.x;
        float y = direction.y;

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

        if (xSize > ySize)
        {
            if (x > 0)
            {
                return right;
            }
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
