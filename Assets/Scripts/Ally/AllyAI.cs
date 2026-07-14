using UnityEngine;

public class AllyAI : MonoBehaviour
{
    public enum AllyState { Idle, Walk, Attack, Dead, Stunned }
    public AllyState currentState = AllyState.Idle;

    [Header("Story")]
    public string requiredFlag = "";

    [Header("Movement & AI")]
    public float moveSpeed = 3f;
    public float followDistance = 3f;
    public float sightRange = 8f;

    [Header("Combat")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;
    public float attackKnockback = 3f;
    public LayerMask enemyLayer;
    public Transform attackPoint;
    public Vector2 attackBoxSize = new Vector2(2f, 1.5f);

    private Rigidbody2D rb;
    private Animator anim;
    private Combat combat;
    private HealthSystem health;
    private Transform playerTarget;
    private Transform currentEnemyTarget;
    
    private float lastAttackTime;
    private bool isAttacking = false;
    private Vector3 originalScale;

    public bool isCompanionActive
    {
        get
        {
            if (string.IsNullOrEmpty(requiredFlag)) return true;
            if (FlagManager.instance == null) return false;
            return FlagManager.instance.HasFlag(requiredFlag);
        }
    }
    
    public static System.Collections.Generic.Dictionary<string, AllyAI> activeCompanions = new System.Collections.Generic.Dictionary<string, AllyAI>();

    void Awake()
    {
        AllySetup setup = GetComponent<AllySetup>();
        string charName = (setup != null && setup.data != null) ? setup.data.characterName : gameObject.name;

        if (activeCompanions.ContainsKey(charName) && activeCompanions[charName] != null && activeCompanions[charName] != this)
        {
            Destroy(gameObject);
            return;
        }
        
        activeCompanions[charName] = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<Combat>();
        health = GetComponent<HealthSystem>();
        originalScale = transform.localScale;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;

    }

    void Update()
    {
        if (!isCompanionActive) return;

        if (health != null && health.currentHP <= 0)
        {
            ChangeState(AllyState.Dead);
            return;
        }

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        if (currentState == AllyState.Dead || currentState == AllyState.Stunned || playerTarget == null) return;

        FindNearestEnemy();

        if (currentEnemyTarget != null)
        {
            float distToEnemy = Vector2.Distance(transform.position, currentEnemyTarget.position);
            
            if (distToEnemy <= attackRange)
            {
                if (!isAttacking) ChangeState(AllyState.Attack);
            }
            else
            {
                ChangeState(AllyState.Walk);
                MoveTowards(currentEnemyTarget.position);
            }
        }
        else
        {
            float distToPlayer = Vector2.Distance(transform.position, playerTarget.position);

            if (distToPlayer > followDistance)
            {
                ChangeState(AllyState.Walk);
                MoveTowards(playerTarget.position);
            }
            else
            {
                ChangeState(AllyState.Idle);
                FaceTarget(playerTarget.position);
            }
        }
    }

    void FindNearestEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, sightRange, enemyLayer);
        float closestDist = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (Collider2D enemy in hitEnemies)
        {
            HealthSystem enemyHealth = enemy.GetComponent<HealthSystem>();
            if (enemyHealth != null && enemyHealth.currentHP > 0)
            {
                float d = Vector2.Distance(transform.position, enemy.transform.position);
                if (d < closestDist)
                {
                    closestDist = d;
                    closestEnemy = enemy.transform;
                }
            }
        }

        currentEnemyTarget = closestEnemy;
    }

    void MoveTowards(Vector2 targetPos)
    {
        FaceTarget(targetPos);
        anim.SetBool("isMoving", true);

        if (!IsGrounded()) return;

        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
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

    void FaceTarget(Vector2 targetPos)
    {
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        if (direction.x > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (direction.x < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    public void ChangeState(AllyState newState)
    {
        if (currentState == newState) return;
        
        currentState = newState;

        if (currentState == AllyState.Idle || currentState == AllyState.Attack || currentState == AllyState.Stunned)
        {
            anim.SetBool("isMoving", false);
            if (currentState != AllyState.Stunned) 
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (currentState == AllyState.Attack)
        {
            TryAttack();
        }
        else if (currentState == AllyState.Dead)
        {
            isAttacking = false;
            anim.SetBool("isMoving", false);
            anim.ResetTrigger("Attack");
            rb.linearVelocity = Vector2.zero;
            this.enabled = false;
        }
        else if (currentState == AllyState.Idle)
        {
            anim.ResetTrigger("Attack");
        }
    }

    void TryAttack()
    {
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            isAttacking = true;
            
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            anim.SetBool("isMoving", false);
            
            if (currentEnemyTarget != null) FaceTarget(currentEnemyTarget.position);
            
            anim.SetTrigger("Attack");
        }
        else
        {
            ChangeState(AllyState.Idle);
        }
    }

    public void DealDamage()
    {
        if (attackPoint == null) return;
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position, attackBoxSize, 0f, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            HealthSystem enemyHealth = enemy.GetComponent<HealthSystem>();
            if (enemyHealth != null && enemyHealth.currentHP > 0)
            {
                combat.AttackTarget(enemyHealth, attackKnockback);
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
        ChangeState(AllyState.Idle);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(attackPoint.position, attackBoxSize);
        }
    }
}
