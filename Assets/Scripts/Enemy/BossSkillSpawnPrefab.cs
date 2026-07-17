using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class BossSkillSpawnPrefab : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject prefabToSpawn;
    [Tooltip("Titik munculnya prefab. Jika kosong, akan muncul di tengah badan Boss.")]
    public Transform spawnPoint;
    
    private Combat combat;
    private EnemyAI ai;
    
    void Start()
    {
        combat = GetComponent<Combat>();
        ai = GetComponent<EnemyAI>();
    }

    /// <summary>
    /// Panggil fungsi ini lewat "Animation Event" untuk memunculkan prefab slash/tembakan
    /// </summary>
    public void SpawnPrefab()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Gagal spawn! prefabToSpawn belum diisi di Inspector.");
            return;
        }

        if (ai != null && ai.currentState == EnemyAI.EnemyState.Dead) return;

        Transform spawnPos = spawnPoint != null ? spawnPoint : transform;
        GameObject spawned = Instantiate(prefabToSpawn, spawnPos.position, Quaternion.identity);
        
        // Coba hubungkan stats boss ke prefab (jika prefab punya script EnemyProjectile)
        EnemyProjectile proj = spawned.GetComponent<EnemyProjectile>();
        if (proj != null)
        {
            bool isFacingRight = transform.localScale.x > 0;
            proj.Setup(combat, isFacingRight);
        }
    }
}
