using UnityEngine;

public class VFXAction : MonoBehaviour
{
    [Header("VFX Setup")]
    public GameObject vfxPrefab;
    public Transform spawnPoint;

    public void TriggerVFX()
    {
        if (VFXManager.instance == null)
        {
            Debug.LogWarning("VFXAction: VFXManager.instance tidak ditemukan di scene! Pastikan ada script VFXManager di hirarki.");
            return;
        }
        if (vfxPrefab == null)
        {
            Debug.LogWarning("VFXAction: vfxPrefab belum diisi di inspector!");
            return;
        }
        if (spawnPoint == null)
        {
            Debug.LogWarning("VFXAction: spawnPoint belum diisi di inspector!");
            return;
        }

        VFXManager.instance.PlayCustomVFX(vfxPrefab, spawnPoint);
    }
}
