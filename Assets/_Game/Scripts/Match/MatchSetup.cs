using UnityEngine;

//Puts the two fighters of a match in the arena
public class MatchSetup : MonoBehaviour
{
    public enum Players { one, two }

    //Layers of the helmets, so that each fighter's view can leave out their own
    const string helmetLayerOne = "P1Ex";
    const string helmetLayerTwo = "P2Ex";

    //The match that was picked in the menu
    public static MatchDefinition Chosen;

    //Played when the arena is opened without going through the menu
    [SerializeField] MatchDefinition defaultMatch;

    [SerializeField] Transform playerOneStart;
    [SerializeField] Transform playerTwoStart;

    [SerializeField] SwordGameMode gameMode;
    [SerializeField] GameObject king;
    [SerializeField] CameraManager kingCam;

    private SwordController playerOne;
    private SwordController playerTwo;

    public SwordGameMode GetGameMode() { return gameMode; }
    public Transform GetPlayerOneStart() { return playerOneStart; }
    public GameObject GetKing() { return king; }
    public CameraManager GetKingCam() { return kingCam; }
    public SwordController GetFighter(Players player) { return player == Players.one ? playerOne : playerTwo; }

    /* AWAKE
     * 1 - Make both fighters inside an inactive object, so that they don't wake up yet
     * 2 - Tell them about the match and each other
     * 3 - Move them into the arena, which wakes them up. Player one goes first so that they get the first controller
     */
    void Awake()
    {
        MatchDefinition match = Chosen != null ? Chosen : defaultMatch;

        //1
        GameObject waitingRoom = new GameObject("Waiting Room");
        waitingRoom.SetActive(false);
        playerOne = Make(match.GetPlayerOne(), playerOneStart, waitingRoom.transform);
        playerTwo = Make(match.GetPlayerTwo(), playerTwoStart, waitingRoom.transform);

        //2
        playerOne.Setup(match.GetPlayerOne(), playerTwo, this);
        playerTwo.Setup(match.GetPlayerTwo(), playerOne, this);
        playerOne.SetView(LayerMask.NameToLayer(helmetLayerOne), true);
        playerTwo.SetView(LayerMask.NameToLayer(helmetLayerTwo), false);
        kingCam.focus = playerOne.transform;

        //3
        playerOne.transform.SetParent(null);
        playerTwo.transform.SetParent(null);
        Destroy(waitingRoom);
    }

    SwordController Make(FighterDefinition fighter, Transform start, Transform parent)
    {
        return Instantiate(fighter.GetPrefab(), start.position, start.rotation, parent);
    }
}
