using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public static VFXManager instance;

    [Header("Global VFX Prefabs")]
    public GameObject levelUpVFX;
    public GameObject hitVFX;
    public GameObject deathVFX;

    [Header("VFX Duration")]
    public float levelUpDuration = 1.5f;
    public float hitDuration = 1f;
    public float deathDuration = 2f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayHitVFX(Vector3 position)
    {
        if (hitVFX != null)
        {
            GameObject vfx = Instantiate(hitVFX, position, Quaternion.identity);
            Destroy(vfx, hitDuration);
        }
    }

    public void PlayLevelUpVFX(Transform target)
    {
        if (levelUpVFX != null)
        {
            GameObject vfx = Instantiate(levelUpVFX, target.position, Quaternion.identity, target);
            Destroy(vfx, levelUpDuration);
        }
    }

    public void PlayDeathVFX(Vector3 position)
    {
        if (deathVFX != null)
        {
            GameObject vfx = Instantiate(deathVFX, position, Quaternion.identity);
            Destroy(vfx, deathDuration);
        }
    }

    public void PlayCustomVFX(GameObject prefab, Transform spawnPoint)
    {
        if (prefab != null && spawnPoint != null)
        {
            Instantiate(prefab, spawnPoint.position, prefab.transform.rotation);
        }
    }
}
