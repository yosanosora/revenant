using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [Tooltip("Waktu dalam detik sebelum objek ini otomatis hancur.")]
    public float delay = 2f;

    void Start()
    {
        Destroy(gameObject, delay);
    }
}
