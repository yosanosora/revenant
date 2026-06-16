using UnityEngine;
public class Combat : MonoBehaviour
{
    private Stats stats;

    public void Init(Stats s)
    {
        stats = s;
    }

    public void AttackTarget(HealthSystem target)
    {
        float damage = (stats.baseAttack * 0.8f) - (target.GetDefense() * 0.5f);
        damage = Mathf.Max(damage, 1f);

        target.TakeDamage(damage);
    }
}