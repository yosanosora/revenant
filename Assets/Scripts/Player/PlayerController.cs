using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private float moveInput;

    [Header("Animation")]
    private Animator anim;
    private SpriteRenderer sr;

    [Header("State")]
    public bool hasWeapon = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        UpdateAnimationState();
    }

    void Update()
    {
        moveInput = Input.GetAxis("Horizontal");

        if (moveInput > 0)
            sr.flipX = false;
        else if (moveInput < 0)
            sr.flipX = true;

        anim.SetFloat("speed", Mathf.Abs(moveInput));
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void SetWeapon(bool value)
    {
        hasWeapon = value;
        UpdateAnimationState();
    }

    void UpdateAnimationState()
    {
        anim.SetBool("hasWeapon", hasWeapon);
    }
}