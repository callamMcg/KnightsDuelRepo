using UnityEngine;
using System.Collections.Generic;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] List<List<GameObject>> buttons;

    public List<List<GameObject>> GetButtons() {  return buttons; }
}
