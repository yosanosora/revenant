using UnityEngine;
using UnityEngine.Events;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { Idle, Chase, Attack, Stunned, Dead }
    public EnemyState currentState = EnemyState.Idle;

    public Transform target;
    public float moveSpeed = 2f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public float attackKnockback = 3f;

    [Header("Behavior")]
    [Tooltip("Jika dicentang, musuh akan selalu mengejar pemain di manapun ia berada (misal untuk Boss/Ambush)")]
    public bool omnipresent = false;

    [Header("Boss Settings")]
    public bool isBoss = false;
    [Tooltip("Persentase HP untuk masuk Phase 2 (0.5 = 50%)")]
    public float phase2HpThreshold = 0.5f;
    [HideInInspector] public bool isInPhase2 = false;

    [Header("Phase 2 Special Attack")]
    public float specialAttackCooldown = 5f;
    public string specialAttackTrigger = "Attack2";
    [Tooltip("Event yang terpanggil bersamaan saat trigger Attack2 aktif. Gunakan untuk mengaktifkan script Boss Skill khusus (Thrust, Slam, dll).")]
    public UnityEvent onSpecialAttack;

    [Header("Hitbox Setup")]
    public Transform attackPoint;
    public Vector2 attackBoxSize = new Vector2(2f, 1.5f);
    public LayerMask playerLayer;

    private bool isAttacking = false;
    private float lastAttackTime;
    private float lastSpecialAttackTime;
    private Rigidbody2D rb;
    private Animator anim;
    private Combat combat;
    private HealthSystem health;
    private HealthSystem targetHealth;
    private Vector3 originalScale;
    private PhysicsMaterial2D dynamicMat;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<Combat>();
        health = GetComponent<HealthSystem>();
        originalScale = transform.localScale;

        dynamicMat = new PhysicsMaterial2D("DynamicEnemyMat");
        dynamicMat.friction = 0f;
        dynamicMat.bounciness = 0f;
        rb.sharedMaterial = dynamicMat;
    }

    void Update()
    {
        if (health != null)
        {
            if (health.currentHP <= 0)
            {
                ChangeState(EnemyState.Dead);
                return;
            }

            if (isBoss && !isInPhase2 && health.currentHP <= health.GetMaxHP() * phase2HpThreshold)
            {
                isInPhase2 = true;
            }
        }

        FindNearestTarget();

        if (target == null)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        float dist = Vector2.Distance(transform.position, target.position);

        switch (currentState)
        {
            case EnemyState.Stunned:
                break;
            case EnemyState.Idle:
                if (omnipresent || dist <= attackRange * 3f)
                    ChangeState(EnemyState.Chase);
                break;

            case EnemyState.Chase:
                if (dist > attackRange)
                    MoveToTarget();
                else
                    ChangeState(EnemyState.Attack);
                break;

            case EnemyState.Attack:
                if (isAttacking) break;

                if (dist > attackRange)
                    ChangeState(EnemyState.Chase);
                else
                    TryAttack();
                break;

            case EnemyState.Dead:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    public void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        
        currentState = newState;

        if (currentState == EnemyState.Idle || currentState == EnemyState.Attack || currentState == EnemyState.Stunned)
        {
            anim.SetBool("isMoving", false);
            if (currentState != EnemyState.Stunned) 
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (currentState == EnemyState.Dead)
        {
            isAttacking = false;
            anim.SetBool("isMoving", false);
            anim.ResetTrigger("Attack");
            rb.linearVelocity = Vector2.zero;
            
            // Drop Gold
            EnemySetup setup = GetComponent<EnemySetup>();
            if (setup != null)
            {
                int goldReward = setup.GetLevel() * 50;
                if (InventoryManager.Instance != null)
                {
                    InventoryManager.Instance.AddGold(goldReward);
                    Debug.Log($"Enemy died! Dropped {goldReward} gold.");
                }
            }

            this.enabled = false;
        }
        else if (currentState == EnemyState.Idle)
        {
            anim.ResetTrigger("Attack");
        }
    }

    void FaceTarget()
    {
        if (target == null) return;
        Vector2 direction = (target.position - transform.position).normalized;
        if (direction.x > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (direction.x < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    void MoveToTarget()
    {
        anim.SetBool("isMoving", true);

        if (!IsGrounded()) return;

        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        FaceTarget();
    }

    bool IsGrounded()
    {
        Collider2D coll = GetComponent<Collider2D>();
        if (coll != null)
        {
            return Physics2D.Raycast(coll.bounds.center, Vector2.down, coll.bounds.extents.y + 0.1f, LayerMask.GetMask("Default", "Ground"));
        }
        return true;
    }

    void TryAttack()
    {
        FaceTarget();

        bool canSpecial = isBoss && isInPhase2 && (Time.time >= lastSpecialAttackTime + specialAttackCooldown);

        if (Time.time >= lastAttackTime + attackCooldown || canSpecial)
        {
            isAttacking = true;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            anim.SetBool("isMoving", false);

            if (canSpecial)
            {
                lastSpecialAttackTime = Time.time;
                anim.SetTrigger(specialAttackTrigger);
                onSpecialAttack?.Invoke();
            }
            else
            {
                lastAttackTime = Time.time;
                anim.SetTrigger("Attack");
            }
        }
    }

    public void DealDamage()
    {
        Collider2D[] hitPlayers = Physics2D.OverlapBoxAll(attackPoint.position, attackBoxSize, 0f, playerLayer);

        foreach (Collider2D player in hitPlayers)
        {
            HealthSystem ph = player.GetComponent<HealthSystem>();
            if (ph != null && ph.currentHP > 0)
            {
                combat.AttackTarget(ph, attackKnockback);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, attackBoxSize);
    }

    public void EndAttack()
    {
        isAttacking = false;
    }

    void FindNearestTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject ally = GameObject.FindGameObjectWithTag("Ally");

        Transform closest = null;
        float closestDist = Mathf.Infinity;

        if (player != null)
        {
            HealthSystem ph = player.GetComponent<HealthSystem>();
            if (ph != null && ph.currentHP > 0)
            {
                closestDist = Vector2.Distance(transform.position, player.transform.position);
                closest = player.transform;
            }
        }

        if (ally != null)
        {
            HealthSystem ah = ally.GetComponent<HealthSystem>();
            if (ah != null && ah.currentHP > 0)
            {
                float dist = Vector2.Distance(transform.position, ally.transform.position);
                if (dist < closestDist)
                {
                    closest = ally.transform;
                }
            }
        }

        target = closest;
        if (target != null)
        {
            targetHealth = target.GetComponent<HealthSystem>();
        }
        else
        {
            targetHealth = null;
        }
    }
}