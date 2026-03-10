using UnityEngine;
using System.Collections.Generic;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] List<GameObject> buttonParents;
    List<GameObject> buttonGroup;
    List<List<GameObject>> buttons;

    public List<List<GameObject>> GetButtons() 
    {
        foreach (GameObject parent in buttonParents)
        {

            foreach(Transform child in parent.transform)
            {
                buttonGroup.Add(child.gameObject);
            }
            buttons.Add(buttonGroup);
            buttonGroup.Clear();
        }
        List<List<GameObject>> toReturn = buttons;
        buttons.Clear();
        return toReturn; 
    }
}
