using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Stances = StanceController.Stances;

/* A sword fighter. This holds the fighter's Inspector values and decides what the fighter does in each state
 * The work itself is done by:
 * FighterHealth, FighterStamina - how much is left
 * StanceController, FighterArm - how the arms and the sword move
 * FighterMovement - where the body is and which way it faces
 * FighterCamera - the fighter's view
 * SwordUI and AudioController listen to the events
 */
public class SwordController : MonoBehaviour
{
    //-------------INSPECTOR VALUES-------------\\

    //Stats Object
    [SerializeField] SwordFighterStats stats;

    //UI Assignment
    [SerializeField] Canvas UI;

    //Game World References
    [SerializeField] SwordGameMode gameMode;
    [SerializeField] SwordController enemy;
    [SerializeField] GameObject king;
    [SerializeField] CameraManager kingCam;

    //Hit Boxes
    [SerializeField] Armour helm;
    [SerializeField] Armour brestPlate;
    [SerializeField] Armour rShoulderPlate;
    [SerializeField] Armour rBracer;
    [SerializeField] Armour lShoulderPlate;
    [SerializeField] Armour lBracer;

    //Moving Limbs
    [SerializeField] MovingLimb rShoulder;
    [SerializeField] MovingLimb rElbow;
    [SerializeField] MovingLimb rWrist;
    [SerializeField] MovingLimb lShoulder;
    [SerializeField] MovingLimb lElbow;
    [SerializeField] MovingLimb lWrist;

    //Stances
    [SerializeField] SwordStance basicStance;
    [SerializeField] SwordStance offensiveStance;
    [SerializeField] SwordStance defensiveStance;
    [SerializeField] SwordStance topLeftStance;
    [SerializeField] SwordStance topRightStance;
    [SerializeField] SwordStance bottomLeftStance;
    [SerializeField] SwordStance bottomRightStance;
    [SerializeField] SwordStance tiredStance;

    //Sword
    [SerializeField] Sword2 sword;
    [SerializeField] float readyTimerMax;

    //Body
    [SerializeField] GameObject body;
    [SerializeField] float maxDistance;
    [SerializeField] Camera eyes;

    //-------------VARIABLES-------------\\

    //Parts of the fighter
    public FighterHealth Health { get; private set; }
    public FighterStamina Stamina { get; private set; }
    private StanceController stance;
    private FighterMovement movement;
    private FighterCamera view;

    //State Machine
    public enum States { ready, fighting, rebounding, dead, won }
    private States state;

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

    //-------------UNITY METHODS------------\\

    void Awake()
    {
        Health = new FighterHealth(stats.GetMaxHealth());
        Health.Died += () => SetState(States.dead);
        Stamina = new FighterStamina(stats);
        movement = new FighterMovement(transform, stats, gameMode);
        view = new FighterCamera(eyes.transform);
        stance = new StanceController(
            new Dictionary<Stances, SwordStance>
            {
                { Stances.basic, basicStance },
                { Stances.offensive, offensiveStance },
                { Stances.defensive, defensiveStance },
                { Stances.topLeft, topLeftStance },
                { Stances.topRight, topRightStance },
                { Stances.bottomLeft, bottomLeftStance },
                { Stances.bottomRight, bottomRightStance },
                { Stances.tired, tiredStance }
            },
            new FighterArm(transform, rShoulder, rElbow, rWrist),
            new FighterArm(transform, lShoulder, lElbow, lWrist),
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
        MoveWeapon();

        if (state == States.won)
            return;

        if (readyTimer > 0 && state != States.ready)
            SetState(States.ready);
        movement.Move();
        view.Shake();

        Stamina.Recharge(Time.deltaTime);
        if (stance.Current == Stances.tired && !Stamina.IsLow)
            stance.Set(Stances.basic);
    }

    //-------------STATE MACHINE------------\\

    public void SetState(States newState)
    {
        if (state == States.won || state == States.dead) return;

        state = newState;

        switch (state)
        {
            case States.ready:
                stance.Set(Stances.bottomLeft);
                if (king != null)
                    focus = king;
                break;
            case States.fighting:
                if (enemy != null)
                    focus = enemy.gameObject;
                if (stance.Current == Stances.bottomLeft)
                    stance.Set(Stances.basic);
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

    //Manage how the arms are rotated depending on the state
    void MoveWeapon()
    {
        switch (state)
        {
            case States.ready:
                PrepareToFight();
                stance.Rotate(weaponInput, weaponInput);
                gameMode.StartRecording();
                break;

            case States.fighting:
                sword.SetForceDirection(weaponInput.x < 0 ? Vector3.left : Vector3.right);
                stance.Rotate(weaponInput * stance.SwordSpeed, weaponInput * stance.SwordSpeed);
                break;

            case States.rebounding:
                reboundTimer -= Time.deltaTime;
                if (reboundTimer < 0)
                    SetState(States.fighting);
                stance.Rotate(rRebound ? reboundInput : weaponInput, lRebound ? reboundInput : weaponInput);
                break;

            case States.won:
                stance.Rotate(Vector2.zero, Vector2.zero);
                kingCam.ManagePlayback(weaponInput.x);
                break;
        }

        if (weaponInput.magnitude > stats.GetSwingThreshold())
            SpendStamina(stance.SwingCost * Time.deltaTime);
    }

    //Draw the sword once the weapon has been held up for long enough
    void PrepareToFight()
    {
        if (readyTimer < 0)
        {
            SetState(States.fighting);
            stance.Set(Stances.basic);
            WeaponDrawn?.Invoke();
        }
        else if (weaponInput.y > 0) readyTimer -= Time.deltaTime;
        else readyTimer += Time.deltaTime;
        readyTimer = Mathf.Clamp(readyTimer, -0.1f, readyTimerMax);
    }

    void SpendStamina(float cost)
    {
        Stamina.Spend(cost, stance.StaminaCooldown);
        if (Stamina.IsLow)
            stance.Set(Stances.tired);
    }

    IEnumerator Winning()
    {
        stance.Set(Stances.topRight);
        yield return new WaitForSeconds(2);
        focus = king;
        float timeDelay = GetComponent<AudioController>().Win();
        yield return new WaitForSeconds(timeDelay);
        stance.Set(Stances.bottomLeft);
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

    //Stop limb rotation and rebound off of something
    public void Rebound(Vector3 normal, float coefficiency, float time, bool right, bool left)
    {
        SetState(States.rebounding);
        if (state != States.rebounding) return;

        Vector3 relativeNormal = transform.TransformDirection(normal);
        reboundInput = new Vector2(relativeNormal.x, relativeNormal.y) * coefficiency;

        reboundTimer = time;
        rRebound = right;
        lRebound = left && stance.Current != Stances.defensive;
    }

    //-----------------------INPUT METHODS----------------------\\

    //Change the weapon input
    public void OnMoveWeapon(InputAction.CallbackContext action) { weaponInput = action.ReadValue<Vector2>(); }

    //When first pressed, step
    public void OnMoveBody(InputAction.CallbackContext action)
    {
        if (!action.started) return;

        Stepped?.Invoke();
        movement.Step(action.ReadValue<Vector2>(), enemy.transform.position, maxDistance);
        SpendStamina(stats.GetStepCost());
    }

    //Change to the right stance
    public void OnOffensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.offensive); }
    public void OnDefensive(InputAction.CallbackContext action) { HandleStanceChange(action, Stances.defensive); }

    //If the stance was cancled set stance to basic, otherwise set stance to new stance
    void HandleStanceChange(InputAction.CallbackContext action, Stances newStance)
    {
        if (stance.Current == Stances.tired || state != States.fighting) return;
        stance.Set(action.canceled ? Stances.basic : newStance);
    }

    //Restart Game
    public void OnBottomLeft(InputAction.CallbackContext action)
    {
        if ((state == States.dead || state == States.won) && action.performed)
            SceneManager.LoadScene("Menu");
    }
}
