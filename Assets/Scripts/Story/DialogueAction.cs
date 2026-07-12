using UnityEngine;
using UnityEngine.Events;

public class DialogueAction : MonoBehaviour
{
    [Header("Dialogue To Play")]
    public DialogueData dialogueData;

    [Header("Next Action (Optional)")]
    [Tooltip("Event ini akan dipanggil otomatis setelah dialog di atas selesai dibaca.")]
    public UnityEvent onDialogueEnd;

    public void PlayDialogue()
    {
        if (DialogueManager.instance != null && dialogueData != null)
        {
            PlayerController pc = null;
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) pc = playerObj.GetComponent<PlayerController>();

            DialogueManager.instance.StartDialogue(dialogueData, pc, () => 
            {
                onDialogueEnd?.Invoke();
            });
        }
    }
}
