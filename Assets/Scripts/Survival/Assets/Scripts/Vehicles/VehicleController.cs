
using UnityEngine;
using UnityEngine.Events;

public class SurvivalSystem : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float health = 100f;

    [Header("Hunger")]
    public float maxHunger = 100f;
    public float hunger = 100f;
    public float hungerDrain = 0.35f;

    [Header("Thirst")]
    public float maxThirst = 100f;
    public float thirst = 100f;
    public float thirstDrain = 0.6f;

    [Header("Temperature")]
    public float bodyTemperature = 37f;
    public float normalTemperature = 37f;
    public float temperatureDamage = 2f;

    [Header("Bleeding")]
    public bool isBleeding = false;
    public float bleedingDamage = 3f;

    [Header("Events")]
    public UnityEvent onDeath;
    public UnityEvent onHealthChanged;

    private bool isDead;

    void Update()
    {
        if (isDead) return;

        UpdateHunger();
        UpdateThirst();
        UpdateTemperature();
        UpdateBleeding();

        hunger = Mathf.Clamp(hunger, 0f, maxHunger);
        thirst = Mathf.Clamp(thirst, 0f, maxThirst);
        health = Mathf.Clamp(health, 0f, maxHealth);

        if (health <= 0f)
            Die();
    }

    void UpdateHunger()
    {
        hunger -= hungerDrain * Time.deltaTime;

        if (hunger <= 0f)
            TakeDamage(2f * Time.deltaTime);
    }

    void UpdateThirst()
    {
        thirst -= thirstDrain * Time.deltaTime;

        if (thirst <= 0f)
            TakeDamage(3f * Time.deltaTime);
    }

    void UpdateTemperature()
    {
        float difference =
            Mathf.Abs(bodyTemperature - normalTemperature);

        if (difference > 2f)
            TakeDamage(temperatureDamage * Time.deltaTime);
    }

    void UpdateBleeding()
    {
        if (isBleeding)
            TakeDamage(bleedingDamage * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        health = Mathf.Clamp(health, 0f, maxHealth);

        onHealthChanged?.Invoke();

        if (health <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        health = Mathf.Clamp(
            health + amount, 0f, maxHealth);

        onHealthChanged?.Invoke();
    }

    public void EatFood(float amount)
    {
        hunger = Mathf.Clamp(
            hunger + amount, 0f, maxHunger);
    }

    public void DrinkWater(float amount)
    {
        thirst = Mathf.Clamp(
            thirst + amount, 0f, maxThirst);
    }

    public void UseBandage()
    {
        isBleeding = false;
        Heal(10f);
    }

    public void SetTemperature(float temperature)
    {
        bodyTemperature = temperature;
    }

    public void StartBleeding()
    {
        isBleeding = true;
    }

    public void StopBleeding()
    {
        isBleeding = false;
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        onDeath?.Invoke();

        Debug.Log("PLAYER DIED!");
    }

    public void Revive()
    {
        isDead = false;
        health = maxHealth;
        hunger = 50f;
        thirst = 50f;
        isBleeding = false;
    }
}
