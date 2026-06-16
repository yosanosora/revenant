using UnityEngine;

public static class DamageCalculator
{
    public static float CalculateDamage(float attack, float defense)
    {
        float damage = (attack * 0.8f) - (defense * 0.5f);
        return Mathf.Max(damage, 1f);
    }
}