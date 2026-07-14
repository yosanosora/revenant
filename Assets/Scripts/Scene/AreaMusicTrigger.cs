using UnityEngine;

public class AreaMusicTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip targetBGM;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (targetBGM != null && MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(targetBGM);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (targetBGM != null && MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(targetBGM);
    }
}