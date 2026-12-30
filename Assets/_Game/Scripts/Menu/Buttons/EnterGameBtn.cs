using UnityEngine;

public class EnterGameBtn : ButtonBehaviour
{
    //Level to be loaded
    [SerializeField] string level;
    //Match to be played in the level
    [SerializeField] MatchDefinition match;
    //Reference to the controller
    [SerializeField] MenuController controller;
    //Reference to the kneel menu
    [SerializeField] MenuController.Menus menu;

    //Ready the level to be loaded and move to kneel menu
    public override void Clicked()
    {
        MatchSetup.Chosen = match;
        controller.SetLevel(level);
        controller.ChangeMenu(menu);
    }
}
