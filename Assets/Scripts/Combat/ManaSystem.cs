using UnityEngine;

public class ManaSystem : MonoBehaviour
{
    private Stats stats;
    public float currentMana { get; private set; }

    public void Init(Stats s)
    {
        stats = s;
        currentMana = GetMaxMana();
    }

    public float GetMaxMana()
    {
        return stats.MaxMana;
    }

    public bool ConsumeMana(float amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            return true;
        }
        return false;
    }

    public void RestoreManaPercentage(float percentage)
    {
        float amount = GetMaxMana() * percentage;
        currentMana += amount;
        currentMana = Mathf.Min(currentMana, GetMaxMana());
    }

    public void SetMana(float value)
    {
        currentMana = value;
    }

    public void RestoreMana(float amount)
    {
        currentMana += amount;
        currentMana = Mathf.Min(currentMana, GetMaxMana());
    }
}
