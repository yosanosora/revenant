using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Kecepatan luncur slash/projectile. Isi 0 jika hanya ingin berupa tebasan diam.")]
    public float speed = 10f;
    [Tooltip("Lama waktu sebelum prefab dihancurkan otomatis.")]
    public float lifeTime = 3f;
    [Tooltip("Pengali damage dari base attack boss.")]
    public float damageMultiplier = 2.0f; 
    public float knockback = 5f;
    public GameObject hitVfxPrefab;

    private Combat enemyCombat;
    private bool isFacingRight = true;
    
    // HashSet untuk mencatat siapa saja yang sudah kena hit, berguna kalau speed 0 (tebasan area)
    private System.Collections.Generic.HashSet<Collider2D> alreadyHit = new System.Collections.Generic.HashSet<Collider2D>();

    public void Setup(Combat combat, bool facingRight)
    {
        enemyCombat = combat;
        isFacingRight = facingRight;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
        
        // Sesuaikan rotasi/arah slash sesuai dengan boss
        if (!isFacingRight)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void Update()
    {
        if (speed > 0)
        {
            float direction = isFacingRight ? 1f : -1f;
            transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (alreadyHit.Contains(col)) return;

        // Kena Player atau Ally
        if (col.CompareTag("Player") || col.CompareTag("Ally"))
        {
            HealthSystem targetHealth = col.GetComponent<HealthSystem>();
            if (targetHealth != null && targetHealth.currentHP > 0)
            {
                alreadyHit.Add(col);

                float totalDmg = 20f * damageMultiplier; // Default fallback

                if (enemyCombat != null)
                {
                    EnemySetup setup = enemyCombat.GetComponent<EnemySetup>();
                    if (setup != null && setup.stats != null)
                    {
                        totalDmg = setup.stats.baseAttack * damageMultiplier;
                    }
                }

                targetHealth.TakeDamage(totalDmg, new Vector2(isFacingRight ? knockback : -knockback, 0));

                if (hitVfxPrefab != null) 
                {
                    Instantiate(hitVfxPrefab, col.transform.position, Quaternion.identity);
                }
            }
        }
    }
}
