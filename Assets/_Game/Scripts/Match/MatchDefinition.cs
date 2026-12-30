using UnityEngine;

//Who fights who. Player one starts on the right of the arena
[CreateAssetMenu(fileName = "Match", menuName = "Scriptable Objects/Match")]
public class MatchDefinition : ScriptableObject
{
    [SerializeField] FighterDefinition playerOne;
    [SerializeField] FighterDefinition playerTwo;

    public FighterDefinition GetPlayerOne() { return playerOne; }
    public FighterDefinition GetPlayerTwo() { return playerTwo; }
}
