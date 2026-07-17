using UnityEngine;
public class Combat : MonoBehaviour
{
    private Stats stats;

    public void Init(Stats s)
    {
        stats = s;
    }

    public void AttackTarget(HealthSystem target, float knockbackPower = 0f)
    {
        if (stats == null) 
        {
            Debug.LogError($"Stats null di Combat pada {gameObject.name}. Pastikan Setup script sudah dijalankan dan data terisi.");
            return;
        }
        
        float damage = (stats.Attack * 0.8f) - (target.GetDefense() * 0.5f);
        damage = Mathf.Max(damage, 1f);

        Vector2 knockbackForce = Vector2.zero;
        if (knockbackPower > 0f)
        {
            Vector2 dir = (target.transform.position - transform.position).normalized;
            dir.y = 0.5f;
            knockbackForce = dir.normalized * knockbackPower;
        }

        bool killed = target.TakeDamage(damage, knockbackForce);

        if (gameObject.CompareTag("Player"))
        {
            ManaSystem mana = GetComponent<ManaSystem>();
            if (mana != null)
            {
                mana.RestoreManaPercentage(0.05f);
                if (killed)
                {
                    mana.RestoreManaPercentage(0.10f);
                }
            }
        }
    }
}