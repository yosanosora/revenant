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
            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.isStunned = true;
                rb.linearVelocity = force;
                yield return new WaitForSeconds(0.2f);
                pc.isStunned = false;
            }
            else
            {
                EnemyAI ai = GetComponent<EnemyAI>();
                if (ai != null)
                {
                    ai.ChangeState(EnemyAI.EnemyState.Stunned);
                    rb.linearVelocity = force;
                    yield return new WaitForSeconds(0.2f);
                    if (ai.currentState == EnemyAI.EnemyState.Stunned)
                        ai.ChangeState(EnemyAI.EnemyState.Idle);
                }
                else
                {
                    AllyAI ally = GetComponent<AllyAI>();
                    if (ally != null)
                    {
                        ally.ChangeState(AllyAI.AllyState.Stunned);
                        rb.linearVelocity = force;
                        yield return new WaitForSeconds(0.2f);
                        if (ally.currentState == AllyAI.AllyState.Stunned)
                            ally.ChangeState(AllyAI.AllyState.Idle);
                    }
                }
            }
        }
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