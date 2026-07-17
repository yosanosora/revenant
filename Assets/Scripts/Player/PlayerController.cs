using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    private Rigidbody2D rb;
    private float moveInput;

    [Header("Jumping")]
    public float jumpForce = 10f;
    public Transform groundCheck;
    public Vector2 groundBoxSize = new Vector2(0.8f, 0.1f);
    public LayerMask groundLayer;
    private bool isGrounded;

    [Header("Animation")]
    private Animator anim;
    private SpriteRenderer sr;

    [Header("State")]
    public bool hasWeapon = false;
    public bool isStunned = false;

    [Header("Attack")]
    public float attackCooldown = 0.5f;
    public float attackKnockback = 5f;
    private float lastAttackTime;
    private bool isAttacking = false;

    [Header("Combat Hitbox")]
    public Transform attackPoint;
    public Vector2 attackBoxSize = new Vector2(2f, 1.5f);
    public LayerMask enemyLayer;

    private RigidbodyConstraints2D originalConstraints;
    private PhysicsMaterial2D dynamicMat;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) originalConstraints = rb.constraints;
    }

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        dynamicMat = new PhysicsMaterial2D("DynamicPlayerMat");
        dynamicMat.friction = 0f;
        dynamicMat.bounciness = 0f;
        rb.sharedMaterial = dynamicMat;

        UpdateAnimationState();
    }

    void OnEnable()
    {
        if (rb != null && originalConstraints != 0)
        {
            rb.constraints = originalConstraints;
        }
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundBoxSize, 0f, groundLayer);

        moveInput = Input.GetAxis("Horizontal");

        SkillCaster sc = GetComponent<SkillCaster>();
        bool isCasting = sc != null && sc.isCasting;

        if (!isCasting && !isAttacking)
        {
            if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
            else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isCasting)
        {
            GetComponent<CharacterSFX>().PlayJump();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (Input.GetMouseButtonDown(0) && !isAttacking && hasWeapon)
        {
            TryAttack();
        }

        if (isAttacking)
        {
            anim.SetFloat("speed", 0);
            return;
        }

        if (!isAttacking)
        {
            anim.SetFloat("speed", Mathf.Abs(moveInput));
        }

        anim.SetFloat("speed", Mathf.Abs(moveInput));
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    void FixedUpdate()
    {
        if (isStunned) return;

        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        SkillCaster sc = GetComponent<SkillCaster>();
        if (sc != null && sc.isCasting)
        {
            // Do not override x velocity here, as some skills (e.g. DashAttack) need to move the player.
            // Just don't apply regular movement.
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void SetWeapon(bool value)
    {
        hasWeapon = value;
        UpdateAnimationState();
    }

    void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown) return;

        lastAttackTime = Time.time;
        isAttacking = true;

        anim.SetTrigger("Attack");
    }

    public void EndAttack()
    {
        isAttacking = false;
        anim.ResetTrigger("Attack");
    }

    void UpdateAnimationState()
    {
        anim.SetBool("hasWeapon", hasWeapon);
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
                GetComponent<Combat>().AttackTarget(enemyHealth, attackKnockback);

                if (enemyHealth.currentHP <= 0)
                {
                }
            }
        }
    }

    public void StopMovement()
    {
        moveInput = 0;
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.constraints = originalConstraints | RigidbodyConstraints2D.FreezePositionX;
        }
        if (anim != null) 
        {
            anim.SetFloat("speed", 0);
            anim.SetFloat("yVelocity", 0);
            anim.SetBool("isGrounded", true);
        }
    }

    public void TeleportTo(Transform targetPoint)
    {
        if (targetPoint == null) return;
        
        if (rb != null)
        {
            rb.position = targetPoint.position;
        }
        else
        {
            transform.position = targetPoint.position;
        }
    }

    public void CutsceneMoveTo(Transform targetPoint)
    {
        if (targetPoint == null) return;
        StopAllCoroutines();
        StartCoroutine(CutsceneMoveRoutine(targetPoint.position));
    }

    private System.Collections.IEnumerator CutsceneMoveRoutine(Vector3 targetPos)
    {
        if (rb != null) rb.constraints = originalConstraints;
        
        while (Mathf.Abs(transform.position.x - targetPos.x) > 0.1f)
        {
            float dir = Mathf.Sign(targetPos.x - transform.position.x);
            
            transform.localScale = new Vector3(dir * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            
            if (anim != null) anim.SetFloat("speed", 1f);
            
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(targetPos.x, transform.position.y, transform.position.z), moveSpeed * Time.deltaTime);
            }

            yield return null;
        }

        if (rb != null) 
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            rb.constraints = originalConstraints | RigidbodyConstraints2D.FreezePositionX; 
        }
        if (anim != null) anim.SetFloat("speed", 0f);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.position, groundBoxSize);
        }
        
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(attackPoint.position, attackBoxSize);
        }
    }
}