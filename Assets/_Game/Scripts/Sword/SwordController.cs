using System;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

/* A sword fighter. This decides what the fighter does in each state
 * Who the fighter is comes from their FighterDefinition, and MatchSetup puts them in the arena
 * The work itself is done by:
 * FighterHealth, FighterStamina - how much is left
 * StanceController, FighterArm - how the arms and the sword move
 * FighterMovement - where the body is and which way it faces
 * FighterCamera - the fighter's view
 * SwordUI and AudioController listen to the events
 * FighterInput gives the commands
 */
public class SwordController : MonoBehaviour
{
    //-------------INSPECTOR VALUES-------------\\

    //Hit Boxes
    [SerializeField] Armour helm;
    [SerializeField] Armour brestPlate;
    [SerializeField] Armour rShoulderPlate;
    [SerializeField] Armour rBracer;
    [SerializeField] Armour lShoulderPlate;
    [SerializeField] Armour lBracer;

    //Joints of the arms
    [SerializeField] Transform rShoulder;
    [SerializeField] Transform rElbow;
    [SerializeField] Transform rWrist;
    [SerializeField] Transform lShoulder;
    [SerializeField] Transform lElbow;
    [SerializeField] Transform lWrist;
    [SerializeField] ArmLimits rArmLimits;
    [SerializeField] ArmLimits lArmLimits;

    //Sword
    [SerializeField] Sword sword;
    [SerializeField] float readyTimerMax;

    //Body
    //The closest to the enemy that a step can end. The sword has to reach them from there
    [SerializeField] float maxDistance;
    [SerializeField] Camera eyes;

    //-------------VARIABLES-------------\\

    //Who this fighter is
    public FighterDefinition Definition { get; private set; }
    private SwordFighterStats stats;

    //The match they are in
    private SwordController enemy;
    private SwordGameMode gameMode;
    private GameObject king;
    private CameraManager kingCam;

    //Parts of the fighter
    public FighterHealth Health { get; private set; }
    public FighterStamina Stamina { get; private set; }
    private StanceController stance;
    private FighterMovement movement;
    private FighterCamera view;

    //State Machine
    public enum States { ready, fighting, rebounding, dead, won }
    private States state;
    private bool FightIsOver { get { return state == States.dead || state == States.won; } }

    //Has this fighter lost their head
    public bool Beheaded { get; private set; }

    //What the fighter is looking at
    private GameObject focus;

    //Time left until the sword is drawn
    private float readyTimer;

    //Weapon movement
    private Vector2 weaponInput;
    private Vector2 reboundInput;
    private float reboundTimer;
    private bool rRebound;
    private bool lRebound;

    //-------------EVENTS------------\\

    public event Action<States> StateChanged;
    public event Action WeaponDrawn;
    public event Action Stepped;
    public event Action LimbSevered;
    //This fighter was hit, with the index of the UI that shows where
    public event Action<int> Hit;
    //This fighter's sword hit something
    public event Action<CollisionManager.collisionTypes> SwordHit;

    //-------------GET FUNCTIONS------------\\

    public float GetHelm() { return helm.GetArmourPercent(); }
    public float GetBrest() { return brestPlate.GetArmourPercent(); }
    public float GetLeftShoulder() { return lShoulderPlate.GetArmourPercent(); }
    public float GetLeftBracer() { return lBracer.GetArmourPercent(); }
    public float GetRightShoulder() { return rShoulderPlate.GetArmourPercent(); }
    public float GetRightBracer() { return rBracer.GetArmourPercent(); }

    //-------------SETUP------------\\

    //This has to be called before the fighter wakes up
    public void Setup(FighterDefinition definition, SwordController opponent, MatchSetup match)
    {
        Definition = definition;
        stats = definition.GetStats();
        enemy = opponent;
        gameMode = match.GetGameMode();
        king = match.GetKing();
        kingCam = match.GetKingCam();

        helm.Setup(definition.GetHelm());
        brestPlate.Setup(definition.GetBrestPlate());
        rShoulderPlate.Setup(definition.GetRShoulderPlate());
        rBracer.Setup(definition.GetRBracer());
        lShoulderPlate.Setup(definition.GetLShoulderPlate());
        lBracer.Setup(definition.GetLBracer());
    }

    //Leave the fighter's own helmet out of their view, and choose if the sound is heard from here
    public void SetView(int helmetLayer, bool listens)
    {
        helm.gameObject.layer = helmetLayer;
        eyes.cullingMask &= ~(1 << helmetLayer);
        eyes.GetComponent<AudioListener>().enabled = listens;
    }

    //Also used in the editor, to show stances
    public FighterArm MakeSwordArm() { return new FighterArm(transform, rShoulder, rElbow, rWrist, rArmLimits); }
    public FighterArm MakeShieldArm() { return new FighterArm(transform, lShoulder, lElbow, lWrist, lArmLimits); }

    //-------------UNITY METHODS------------\\

    void Awake()
    {
        Health = new FighterHealth(stats.GetMaxHealth());
        Health.Died += () => SetState(States.dead);
        Stamina = new FighterStamina(stats);
        movement = new FighterMovement(transform, stats, gameMode);
        view = new FighterCamera(eyes.transform);
        stance = new StanceController(
            MakeSwordArm(),
            MakeShieldArm(),
            sword);

        readyTimer = readyTimerMax;
        if (enemy != null)
            focus = enemy.gameObject;
        SetState(States.ready);
    }

    void Update()
    {
        if (state == States.dead)
        {
            movement.Fall();
            return;
        }

        movement.LookTowards(focus.transform.position);
        MoveArms();

        if (state == States.won)
            return;

        if (readyTimer > 0 && state != States.ready)
            SetState(States.ready);
        movement.Move();
        view.Shake();

        Stamina.Recharge(Time.deltaTime);
        if (stance.Current == Definition.GetTiredStance() && !Stamina.IsLow)
            stance.Set(Definition.GetBasicStance());
    }

    //-------------STATE MACHINE------------\\

    public void SetState(States newState)
    {
        if (state == States.won || state == States.dead) return;

        state = newState;

        switch (state)
        {
            case States.ready:
                stance.Set(Definition.GetReadyStance());
                if (king != null)
                    focus = king;
                break;
            case States.fighting:
                if (enemy != null)
                    focus = enemy.gameObject;
                if (stance.Current == Definition.GetReadyStance())
                    stance.Set(Definition.GetBasicStance());
                stance.SetWaiting();
                break;
            case States.rebounding:
                break;
            case States.dead:
                Health.Kill();
                movement.StartFall();
                enemy.SetState(States.won);
                break;
            case States.won:
                if (king != null)
                    StartCoroutine(Winning());
                break;
        }

        StateChanged?.Invoke(state);
    }

    //Manage how the arms are moved depending on the state
    void MoveArms()
    {
        switch (state)
        {
            case States.ready:
                PrepareToFight();
                stance.MoveArms(weaponInput, weaponInput);
                gameMode.StartRecording();
                break;

            case States.fighting:
                sword.SetForceDirection(weaponInput.x < 0 ? Vector3.left : Vector3.right);
                stance.MoveArms(weaponInput * stance.Current.GetSpeed(), weaponInput * stance.Current.GetSpeed());
                break;

            case States.rebounding:
                reboundTimer -= Time.deltaTime;
                if (reboundTimer < 0)
                    SetState(States.fighting);
                stance.MoveArms(rRebound ? reboundInput : weaponInput, lRebound ? reboundInput : weaponInput);
                break;

            case States.won:
                stance.MoveArms(Vector2.zero, Vector2.zero);
                kingCam.ManagePlayback(weaponInput.x);
                break;
        }

        //After the fight the weapon input only controls the replay
        if (!FightIsOver && weaponInput.magnitude > stats.GetSwingThreshold())
            SpendStamina(stance.Current.GetSwingCost() * Time.deltaTime);
    }

    //Draw the sword once the weapon has been held up for long enough
    void PrepareToFight()
    {
        if (readyTimer < 0)
        {
            SetState(States.fighting);
            stance.Set(Definition.GetBasicStance());
            WeaponDrawn?.Invoke();
        }
        else if (weaponInput.y > 0) readyTimer -= Time.deltaTime;
        else readyTimer += Time.deltaTime;
        readyTimer = Mathf.Clamp(readyTimer, -0.1f, readyTimerMax);
    }

    void SpendStamina(float cost)
    {
        Stamina.Spend(cost, stance.Current.GetStaminaCooldown());
        if (Stamina.IsLow)
            stance.Set(Definition.GetTiredStance());
    }

    IEnumerator Winning()
    {
        stance.Set(Definition.GetVictoryStance());
        yield return new WaitForSeconds(2);
        focus = king;
        float timeDelay = GetComponent<AudioController>().Win();
        yield return new WaitForSeconds(timeDelay);
        stance.Set(Definition.GetReadyStance());
        yield return new WaitForSeconds(timeDelay);
        gameMode.EndGame();
    }

    //-------------HITS------------\\

    public void TakeDamage(float damage) { Health.TakeDamage(damage); }
    public void Push(Vector3 force) { movement.Push(force); }
    public void StartShake() { view.StartShake(Health.Percent); }
    public void SignalHit(int UIIndex) { Hit?.Invoke(UIIndex); }
    public void SignalSwordHit(CollisionManager.collisionTypes target) { SwordHit?.Invoke(target); }

    public void Decapitate()
    {
        Beheaded = true;
        gameMode.head = true;
    }

    public void SeverLimb()
    {
        gameMode.arm = true;
        LimbSevered?.Invoke();
    }

    //Stop following the weapon input and rebound off of something
    public void Rebound(Vector3 normal, float coefficiency, float time, bool right, bool left)
    {
        SetState(States.rebounding);
        if (state != States.rebounding) return;

        reboundInput = GetReboundInput(transform, normal, coefficiency);

        reboundTimer = time;
        rRebound = right;
        lRebound = left && !stance.Current.GetHoldsShield();
    }

    //The weapon input that moves a hand away from what it hit. The normal is in the world, and the input is relative to the fighter
    public static Vector2 GetReboundInput(Transform body, Vector3 normal, float coefficiency)
    {
        Vector3 relativeNormal = body.InverseTransformDirection(normal);
        return new Vector2(relativeNormal.x, relativeNormal.y) * coefficiency;
    }

    //-------------COMMANDS------------\\

    //Set how the weapon is being moved
    public void MoveWeapon(Vector2 direction) { weaponInput = direction; }

    public void Step(Vector2 direction)
    {
        if (FightIsOver) return;

        Stepped?.Invoke();
        movement.Step(direction, enemy.movement, maxDistance);
        SpendStamina(stats.GetStepCost());
    }

    //Only possible while fighting and not tired. During a rebound, the change waits until the rebound is over
    public void ChangeStance(SwordStance newStance)
    {
        if (stance.Current == Definition.GetTiredStance()) return;
        if (state == States.fighting) stance.Set(newStance);
        else if (state == States.rebounding) stance.SetLater(newStance);
    }

    //Only possible once the fight is over
    public void ReturnToMenu()
    {
        if (FightIsOver)
            SceneManager.LoadScene("Menu");
    }
}
