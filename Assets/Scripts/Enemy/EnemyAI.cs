using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { Idle, Chase, Attack, Stunned, Dead }
    public EnemyState currentState = EnemyState.Idle;

    public Transform target;
    public float moveSpeed = 2f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public float attackKnockback = 3f;

    [Header("Hitbox Setup")]
    public Transform attackPoint;
    public Vector2 attackBoxSize = new Vector2(2f, 1.5f);
    public LayerMask playerLayer;

    private bool isAttacking = false;
    private float lastAttackTime;
    private Rigidbody2D rb;
    private Animator anim;
    private Combat combat;
    private HealthSystem health;
    private HealthSystem targetHealth;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<Combat>();
        health = GetComponent<HealthSystem>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (health != null && health.currentHP <= 0)
        {
            ChangeState(EnemyState.Dead);
            return;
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
                if (dist <= attackRange * 3f)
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

        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        FaceTarget();
    }

    void TryAttack()
    {
        FaceTarget();

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            isAttacking = true;
            
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            anim.SetBool("isMoving", false);
            
            anim.SetTrigger("Attack");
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