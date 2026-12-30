using UnityEngine;

public class EnterGameBtn : ButtonBehaviour
{
    //Level to be loaded
    [SerializeField] string level;
    //Reference to the controller
    [SerializeField] MenuController controller;
    //Reference to the kneel menu
    [SerializeField] MenuController.Menus menu;

    //Ready the level to be loaded and move to kneel menu
    public override void Clicked()
    {
        controller.SetLevel(level);
        controller.ChangeMenu(menu);
    }
}
