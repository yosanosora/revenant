using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class BossSkillGroundSlam : MonoBehaviour
{
    [Header("Damage Area")]
    public Transform slamCenter;
    public Vector2 slamBoxSize = new Vector2(5f, 2f);
    public LayerMask playerLayer;
    public float slamKnockback = 10f;

    private EnemyAI ai;
    private Combat combat;

    void Start()
    {
        ai = GetComponent<EnemyAI>();
        combat = GetComponent<Combat>();
    }

    /// <summary>
    /// Panggil fungsi ini lewat "Animation Event" tepat di frame tangan/senjata menghantam tanah!
    /// </summary>
    public void ExecuteSlam()
    {
        if (ai == null || ai.currentState == EnemyAI.EnemyState.Dead) return;

        // Opsional: tambahkan VFX ledakan tanah atau Camera Shake di sini

        // Deteksi area
        Vector2 center = slamCenter != null ? (Vector2)slamCenter.position : (Vector2)transform.position;
        Collider2D[] hitPlayers = Physics2D.OverlapBoxAll(center, slamBoxSize, 0f, playerLayer);

        foreach (Collider2D player in hitPlayers)
        {
            HealthSystem ph = player.GetComponent<HealthSystem>();
            if (ph != null && ph.currentHP > 0)
            {
                // Berikan damage dan efek knockback yang kuat
                if (combat != null)
                {
                    combat.AttackTarget(ph, slamKnockback);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (slamCenter == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(slamCenter.position, slamBoxSize);
    }
}
