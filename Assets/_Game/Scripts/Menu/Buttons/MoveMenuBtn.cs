using UnityEngine;

public class MoveMenuBtn : ButtonBehaviour
{
    //Reference to the controller
    [SerializeField] MenuController controller;
    //Reference to the menu to move to
    [SerializeField] MenuController.Menus menu;

    //Move to menu
    public override void Clicked()
    {
        controller.ChangeMenu(menu);
    }
}
