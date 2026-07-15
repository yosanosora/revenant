using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class EventTrigger2D : MonoBehaviour
{
    public enum TriggerType { OnTriggerEnter, OnInteract, OnSaveArea }
    
    [Header("Trigger Setup")]
    public TriggerType triggerType = TriggerType.OnTriggerEnter;
    
    [Tooltip("Unique ID for AutoSave Area to prevent repeated saving in the same spot")]
    public string saveAreaID = "";
    
    [Tooltip("Titik khusus tempat pemain muncul setelah load (Opsional, gunakan Transform kosong). Jika kosong, titik trigger yang akan digunakan.")]
    public Transform loadSpawnPoint;
    
    [Header("Flag Requirements")]
    [Tooltip("Event HANYA berjalan jika pemain SUDAH punya Flag ini. (Kosongkan jika bebas)")]
    public string requireFlagToTrigger = ""; 
    
    [Tooltip("Flag yang akan DISIMPAN setelah event ini selesai. (Kosongkan jika tidak perlu)")]
    public string flagToSetAfter = ""; 
    
    public bool triggerOnlyOnce = true;
    private bool hasTriggered = false;

    [Header("Optional Dialogue")]
    public DialogueData dialogueToPlay;

    public enum PlayerWeaponAction { None, ForceEquip, ForceUnequip }
    [Header("Quick Player Actions")]
    [Tooltip("Pilih aksi untuk senjata pemain tanpa perlu UnityEvent")]
    public PlayerWeaponAction weaponAction = PlayerWeaponAction.None;

    [Header("Custom Events")]
    [Tooltip("Event Kustom yang berjalan LANGSUNG saat trigger tersentuh (animasi, suara, dll)")]
    public UnityEvent onTriggerEvent;

    [Tooltip("Event Kustom yang berjalan SETELAH dialog selesai (cutscene, gerak NPC, dll)")]
    public UnityEvent onDialogueFinishedEvent;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (triggerType == TriggerType.OnTriggerEnter)
            {
                ExecuteEvent();
            }
            else if (triggerType == TriggerType.OnSaveArea)
            {
                if (!string.IsNullOrEmpty(requireFlagToTrigger) && FlagManager.instance != null && !FlagManager.instance.HasFlag(requireFlagToTrigger))
                {
                    return; // Syarat flag belum terpenuhi, save area tidak aktif
                }

                if (SaveManager.Instance != null)
                {
                    Vector3 savePos = loadSpawnPoint != null ? loadSpawnPoint.position : transform.position;
                    SaveManager.Instance.EnterSaveArea(saveAreaID, savePos);
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (triggerType == TriggerType.OnSaveArea && col.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(requireFlagToTrigger) && FlagManager.instance != null && !FlagManager.instance.HasFlag(requireFlagToTrigger))
            {
                return; // Syarat flag belum terpenuhi, skip exit logic
            }

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.ExitSaveArea(saveAreaID);
            }
        }
    }

    public void Interact()
    {
        if (triggerType == TriggerType.OnInteract)
        {
            ExecuteEvent();
        }
    }

    public void ExecuteEvent()
    {
        if (hasTriggered && triggerOnlyOnce) return;

        if (FlagManager.instance != null)
        {
            if (!string.IsNullOrEmpty(requireFlagToTrigger) && !FlagManager.instance.HasFlag(requireFlagToTrigger))
                return;
                
            if (triggerOnlyOnce && !string.IsNullOrEmpty(flagToSetAfter) && FlagManager.instance.HasFlag(flagToSetAfter))
            {
                hasTriggered = true;
                return;
            }
        }

        hasTriggered = true;

        onTriggerEvent?.Invoke();

        if (dialogueToPlay != null && DialogueManager.instance != null)
        {
            PlayerController pc = null;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) pc = player.GetComponent<PlayerController>();
            
            DialogueManager.instance.StartDialogue(dialogueToPlay, pc, () => 
            {
                OnPostDialogueActions();
            });
        }
        else
        {
            OnPostDialogueActions();
        }
    }

    private void OnPostDialogueActions()
    {
        onDialogueFinishedEvent?.Invoke();

        if (weaponAction == PlayerWeaponAction.ForceEquip || weaponAction == PlayerWeaponAction.ForceUnequip)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                PlayerController pcAction = playerObj.GetComponent<PlayerController>();
                if (pcAction != null)
                {
                    if (weaponAction == PlayerWeaponAction.ForceEquip) pcAction.SetWeapon(true);
                    else if (weaponAction == PlayerWeaponAction.ForceUnequip) pcAction.SetWeapon(false);
                }
            }
        }

        if (FlagManager.instance != null && !string.IsNullOrEmpty(flagToSetAfter))
        {
            FlagManager.instance.SetFlag(flagToSetAfter);
        }
    }
}
