using UnityEngine;

public class CoreGameDDOL : MonoBehaviour
{
    public static CoreGameDDOL instance;

    void Awake()
    {
        // Sistem Singleton untuk menjaga agar hanya ada SATU CoreGameDDOL di seluruh game
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Melindungi objek ini dan semua child-nya dari kehancuran
        }
        else
        {
            Destroy(gameObject); // Jika sudah ada, hancurkan yang baru (kloningan)
        }
    }
}
