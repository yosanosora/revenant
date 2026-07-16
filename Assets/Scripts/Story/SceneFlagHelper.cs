using UnityEngine;

/// <summary>
/// Pasang script ini pada GameObject di Scene Anda.
/// Script ini akan dengan aman memanggil FlagManager tanpa risiko kehilangan referensi DDOL saat pindah scene.
/// </summary>
public class SceneFlagHelper : MonoBehaviour
{
    public void SetFlag(string flagId)
    {
        if (FlagManager.instance != null)
        {
            FlagManager.instance.SetFlag(flagId);
            Debug.Log("Flag diset oleh SceneFlagHelper: " + flagId);
        }
    }

    public void RemoveFlag(string flagId)
    {
        if (FlagManager.instance != null)
        {
            // Panggil fungsi Remove jika FlagManager memiliki fitur hapus flag
            // Jika belum ada, Anda bisa menambahkannya nanti ke FlagManager.cs
            Debug.Log("SceneFlagHelper memanggil RemoveFlag untuk: " + flagId);
        }
    }
}
