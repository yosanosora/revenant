using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    private Stats stats;
    public float currentHP;

     public void Init(Stats s)
    {
        stats = s;
        currentHP = GetMaxHP();
    }

    float GetMaxHP()
    {
        return stats.baseHP + (stats.level * 10f);
    }

    public float GetDefense()
    {
        return stats.baseDefense + (stats.level * 1.5f);
    }

    public void TakeDamage(float dmg)
    {
        currentHP -= dmg;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        GetComponent<Animator>().SetBool("isDead", true);
        Destroy(gameObject, 2f);
    }
}