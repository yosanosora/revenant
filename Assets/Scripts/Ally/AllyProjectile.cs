using UnityEngine;

public class AllyProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public float lifeTime = 3f;
    public GameObject hitVfxPrefab;
    public bool disableKnockback = true;

    private Combat allyCombat;
    private float knockback;
    private bool isFacingRight = true;

    public void Setup(Combat combat, float attackKnockback, bool facingRight)
    {
        allyCombat = combat;
        knockback = disableKnockback ? 0f : attackKnockback;
        isFacingRight = facingRight;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Bergerak lurus ke depan
        float direction = isFacingRight ? 1f : -1f;
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Hanya serang yang ada di layer musuh
        if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            HealthSystem enemyHealth = col.GetComponent<HealthSystem>();
            if (enemyHealth != null && enemyHealth.currentHP > 0)
            {
                // Gunakan stats dari Ally untuk menyerang
                if (allyCombat != null)
                {
                    allyCombat.AttackTarget(enemyHealth, knockback);
                }
                
                // Munculkan efek ledakan/hit jika ada
                if (hitVfxPrefab != null)
                {
                    Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);
                }

                // Hancurkan projectile setelah mengenai musuh
                Destroy(gameObject);
            }
        }
    }
}
