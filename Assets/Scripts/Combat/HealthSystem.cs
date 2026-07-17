using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    private Stats stats;
    public float currentHP;
    private bool isDead = false;

    private Coroutine flashCoroutine;
    private Color originalColor;
    private bool colorInitialized = false;

    [HideInInspector] public bool isTutorialTarget = false;
    public UnityEvent onDeathEvent;

    [Header("Death Options")]
    [Tooltip("Jika di-uncheck, objek tidak akan hilang/Destroy setelah mati (cocok untuk membiarkan mayat Bos).")]
    public bool destroyOnDeath = true;

    [Header("VFX")]
    public Transform vfxSpawnPoint;
    
    [Header("Stun Effect")]
    [Tooltip("Objek (misal icon bintang/pusing) yang aktif saat kena stun lama")]
    public GameObject stunIndicator;
    private float stunTimer = 0f;
    private Coroutine stunRoutine;

    public void Init(Stats s)
    {
        stats = s;
        currentHP = GetMaxHP();
        isDead = false;
    }

    public float GetMaxHP()
    {
        return stats != null ? stats.MaxHP : 100f;
    }

    public float GetDefense()
    {
        return stats != null ? stats.Defense : 0f;
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHP = Mathf.Min(currentHP + amount, GetMaxHP());
    }

    public bool TakeDamage(float dmg, Vector2 knockbackForce = default)
    {
        if (isDead) return false;
        currentHP -= dmg;

        if (VFXManager.instance != null)
        {
            Vector3 spawnPos = (vfxSpawnPoint != null) ? vfxSpawnPoint.position : transform.position;
            VFXManager.instance.PlayHitVFX(spawnPos);
        }

        if (knockbackForce != Vector2.zero)
        {
            bool isBoss = false;
            EnemySetup setup = GetComponent<EnemySetup>();
            if (setup != null) isBoss = setup.IsBoss();

            if (!isBoss)
            {
                StartCoroutine(KnockbackRoutine(knockbackForce));
            }
        }
        
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(HitFlashRoutine());

        if (currentHP <= 0)
        {
            Die();
            return true;
        }
        return false;
    }

    System.Collections.IEnumerator HitFlashRoutine()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            if (!colorInitialized) 
            {
                originalColor = sr.color;
                colorInitialized = true;
            }
            sr.color = new Color(1f, 0.5f, 0.5f, 1f); 
            yield return new WaitForSeconds(0.15f);
            sr.color = originalColor;
        }
    }

    System.Collections.IEnumerator KnockbackRoutine(Vector2 force)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            ApplyStun(0.5f); // 0.5s stun for knockback to prevent ping-pong
            rb.linearVelocity = force;
        }
        yield return null;
    }

    public void ApplyStun(float duration)
    {
        if (isDead) return;
        stunTimer = Mathf.Max(stunTimer, duration);
        if (stunRoutine == null)
            stunRoutine = StartCoroutine(StunProcess());
    }

    private System.Collections.IEnumerator StunProcess()
    {
        SetStunState(true);
        if (stunIndicator != null) stunIndicator.SetActive(true);

        while (stunTimer > 0)
        {
            stunTimer -= Time.deltaTime;
            yield return null;
        }

        SetStunState(false);
        if (stunIndicator != null) stunIndicator.SetActive(false);
        stunRoutine = null;
    }

    private void SetStunState(bool isStunned)
    {
        if (isDead) return;

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.isStunned = isStunned;

        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.ChangeState(isStunned ? EnemyAI.EnemyState.Stunned : EnemyAI.EnemyState.Idle);

        AllyAI ally = GetComponent<AllyAI>();
        if (ally != null) ally.ChangeState(isStunned ? AllyAI.AllyState.Stunned : AllyAI.AllyState.Idle);
    }


    void Die()
    {
        isDead = true; 
        onDeathEvent?.Invoke();

        if (isTutorialTarget) return;

        if (VFXManager.instance != null)
        {
            Vector3 spawnPos = (vfxSpawnPoint != null) ? vfxSpawnPoint.position : transform.position;
            VFXManager.instance.PlayDeathVFX(spawnPos);
        } 

        EnemyXP xpGiver = GetComponent<EnemyXP>();
        if (xpGiver != null) xpGiver.DistributeXP(); 

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Animator anim = GetComponent<Animator>();
        Debug.Log($"[{gameObject.name}] Die() dipanggil. Mengatur isDead ke true di Animator...");
        if (anim != null) 
        {
            anim.SetBool("isDead", true);
            Debug.Log($"[{gameObject.name}] isDead berhasil diset ke true. Status current isDead: {anim.GetBool("isDead")}");
        }
        else
        {
            Debug.LogError($"[{gameObject.name}] Animator TIDAK DITEMUKAN saat mati!");
        }

        if (gameObject.CompareTag("Player") || gameObject.CompareTag("Ally"))
        {
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;

            Combat combat = GetComponent<Combat>();
            if (combat != null) combat.enabled = false;

            if (gameObject.CompareTag("Player") && GameOverManager.Instance != null)
            {
                GameOverManager.Instance.TriggerGameOver();
            }
        }
        else
        {
            if (destroyOnDeath)
            {
                Destroy(gameObject, 1.5f);
            }
        }
    }

    public void Revive(float percentage)
    {
        isDead = false;
        currentHP = GetMaxHP() * percentage;
        
        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) 
        {
            controller.enabled = true;
            controller.isStunned = false;
            controller.EndAttack();
        }

        SkillCaster sc = GetComponent<SkillCaster>();
        if (sc != null)
        {
            sc.OnSkillAnimationEnd();
        }

        AllyAI ally = GetComponent<AllyAI>();
        if (ally != null) 
        {
            ally.enabled = true;
            ally.ChangeState(AllyAI.AllyState.Idle);
        }

        Combat combat = GetComponent<Combat>();
        if (combat != null) combat.enabled = true;

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.Rebind(); // Reset state machine secara menyeluruh agar animasi mati tidak mengunci
            anim.SetBool("isDead", false);
            anim.Play("Idle");
        }
    }
}