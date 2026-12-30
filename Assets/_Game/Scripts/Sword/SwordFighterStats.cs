using UnityEngine;

[CreateAssetMenu(fileName = "SwordFighterStats", menuName = "Scriptable Objects/SwordFighterStats")]
public class SwordFighterStats : ScriptableObject
{
    [SerializeField] float maxHealth;

    [SerializeField] float maxStamina;
    [SerializeField] float minStamina;

    [SerializeField] float staminaRechargeRate;
    [SerializeField] float staminaRechargeBuffer;

    [SerializeField] float swingCost;
    [SerializeField] float swingThreshold;

    [SerializeField] float stepDistance;
    [SerializeField] float stepSpeed;
    [SerializeField] float stepCost;

    [SerializeField] float lookSpeed;

    public float GetMaxHealth() { return maxHealth; }
    public float GetMaxStamina() { return maxStamina; }
    public float GetMinStamina() { return minStamina; }
    public float GetStaminaRechargeRate() {  return staminaRechargeRate; }
    public float GetStaminaRechargeBuffer() {  return staminaRechargeBuffer; }
    public float GetSwingCost() { return swingCost; }
    public float GetSwingThreshold() { return swingThreshold; }
    public float GetStepDistance() {  return stepDistance; }
    public float GetStepSpeed() { return stepSpeed; }
    public float GetStepCost() { return stepCost; }
    public float GetLookSpeed() { return lookSpeed; }
}
