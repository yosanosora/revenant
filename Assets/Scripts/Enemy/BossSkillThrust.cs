using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class BossSkillThrust : MonoBehaviour
{
    [Header("Thrust Settings")]
    [Tooltip("Kekuatan tolakan saat melesat ke depan")]
    public float thrustForce = 15f;
    [Tooltip("Lama boss melesat ke depan")]
    public float thrustDuration = 0.2f;

    private EnemyAI ai;
    private Rigidbody2D rb;

    void Start()
    {
        ai = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Panggil fungsi ini lewat "Animation Event" tepat di frame pedang menusuk maju!
    /// </summary>
    public void ExecuteThrust()
    {
        StartCoroutine(ThrustRoutine());
    }

    private IEnumerator ThrustRoutine()
    {
        if (ai == null || ai.currentState == EnemyAI.EnemyState.Dead) yield break;

        // Tentukan arah berdasarkan rotasi / arah hadap target
        float facingDirection = Mathf.Sign(transform.localScale.x);
        
        // Mulai melesat
        rb.linearVelocity = new Vector2(facingDirection * thrustForce, rb.linearVelocity.y);

        // Tunggu selama durasi melesat
        yield return new WaitForSeconds(thrustDuration);

        // Berhenti melesat
        if (ai.currentState != EnemyAI.EnemyState.Dead)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }
}
