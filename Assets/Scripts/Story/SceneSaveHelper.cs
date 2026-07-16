using UnityEngine;

/// <summary>
/// Pasang script ini pada GameObject di Scene Anda (misal: LockSave / UnlockSave).
/// Script ini akan dengan aman memanggil SaveManager tanpa risiko kehilangan referensi DDOL saat pindah scene.
/// </summary>
public class SceneSaveHelper : MonoBehaviour
{
    public void LockSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LockSave();
            Debug.Log("Save dikunci oleh SceneSaveHelper");
        }
    }

    public void UnlockSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.UnlockSave();
            Debug.Log("Save dibuka oleh SceneSaveHelper");
        }
    }
}
