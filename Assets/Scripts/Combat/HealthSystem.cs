using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    private Stats stats;
    public float currentHP;
    private bool isDead = false;

     public void Init(Stats s)
    {
        stats = s;
        currentHP = GetMaxHP();
        isDead = false;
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
        if (isDead) return;
        currentHP -= dmg;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true; 

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        GetComponent<Animator>().SetBool("isDead", true);

        if (gameObject.CompareTag("Player"))
        {
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;

            Combat combat = GetComponent<Combat>();
            if (combat != null) combat.enabled = false;

            // Panggil sistem Game Over
        }
        else
        {
            Destroy(gameObject, 2f);
        }
    }
}