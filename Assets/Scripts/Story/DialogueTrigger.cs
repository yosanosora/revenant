using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Event Settings")]
    public string eventFlag;
    public DialogueData dialogueData;
    
    private bool hasTriggered = false;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (hasTriggered) return;

        if (col.CompareTag("Player"))
        {
            if (FlagManager.instance != null && !string.IsNullOrEmpty(eventFlag))
            {
                if (FlagManager.instance.HasFlag(eventFlag))
                {
                    hasTriggered = true;
                    return;
                }
            }

            hasTriggered = true;
            
            PlayerController player = col.GetComponent<PlayerController>();
            
            if (DialogueManager.instance != null)
            {
                DialogueManager.instance.StartDialogue(dialogueData, player);
            }

            if (FlagManager.instance != null && !string.IsNullOrEmpty(eventFlag))
            {
                FlagManager.instance.SetFlag(eventFlag);
            }
        }
    }
}
