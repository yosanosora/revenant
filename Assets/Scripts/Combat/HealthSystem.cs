using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    private Stats stats;
    public float currentHP;
    private bool isDead = false;

    [Header("VFX")]
    public Transform vfxSpawnPoint;

     public void Init(Stats s)
    {
        stats = s;
        currentHP = GetMaxHP();
        isDead = false;
    }

    public float GetMaxHP()
    {
        return stats.baseHP + (stats.level * 10f);
    }

    public float GetDefense()
    {
        return stats.baseDefense + (stats.level * 1.5f);
    }

    public bool TakeDamage(float dmg)
    {
        if (isDead) return false;
        currentHP -= dmg;

        if (VFXManager.instance != null)
        {
            Vector3 spawnPos = (vfxSpawnPoint != null) ? vfxSpawnPoint.position : transform.position;
            VFXManager.instance.PlayHitVFX(spawnPos);
        }

        if (currentHP <= 0)
        {
            Die();
            return true;
        }
        return false;
    }

    void Die()
    {
        isDead = true; 

        if (VFXManager.instance != null)
        {
            Vector3 spawnPos = (vfxSpawnPoint != null) ? vfxSpawnPoint.position : transform.position;
            VFXManager.instance.PlayDeathVFX(spawnPos);
        } 

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        GetComponent<Animator>().SetBool("isDead", true);

        if (gameObject.CompareTag("Player"))
        {
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;

            Combat combat = GetComponent<Combat>();
            if (combat != null) combat.enabled = false;
        }
        else
        {
            Destroy(gameObject, 1.5f);
        }
    }
}