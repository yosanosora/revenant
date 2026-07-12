using UnityEngine;

public class AreaMusicTrigger : MonoBehaviour
{
    [SerializeField] private int areaID;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        MusicManager.Instance.EnterArea(areaID);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        MusicManager.Instance.EnterArea(areaID);
    }
}