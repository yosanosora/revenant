using UnityEngine;
using UnityEngine.Events;

public class TreasureChest : MonoBehaviour
{
    [Header("Chest Identification")]
    [Tooltip("Unique flag name for this chest, e.g. 'chest_shoreham_01'")]
    public string chestFlag;

    [Header("Visuals")]
    public Sprite closedSprite;
    public Sprite openedSprite;
    public SpriteRenderer spriteRenderer;

    [Header("Rewards")]
    public int goldReward;
    public ItemData itemReward;
    public int itemAmount = 1;

    [Header("Optional Setup")]
    public GameObject interactPrompt; // A UI prompt that shows up when near the chest
    public UnityEvent onChestOpened;

    private bool isOpened = false;
    private bool playerInRange = false;

    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        // Check if chest was already opened in previous sessions
        if (FlagManager.instance != null && FlagManager.instance.HasFlag(chestFlag))
        {
            SetOpenedState();
        }
        else
        {
            if (spriteRenderer != null && closedSprite != null)
                spriteRenderer.sprite = closedSprite;
        }
    }

    void Update()
    {
        if (playerInRange && !isOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        if (isOpened) return;

        isOpened = true;

        if (spriteRenderer != null && openedSprite != null)
        {
            spriteRenderer.sprite = openedSprite;
        }

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        // Mainkan suara peti dibuka secara langsung lewat kode
        if (SFXManager.instance != null)
        {
            SFXManager.instance.PlaySFX("chest_open");
        }

        // Give Rewards
        if (goldReward > 0 && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddGold(goldReward);
            Debug.Log($"Chest opened! Found {goldReward} gold.");
        }

        if (itemReward != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(itemReward, itemAmount);
            Debug.Log($"Chest opened! Found {itemAmount}x {itemReward.itemName}.");
        }

        // Save State
        if (FlagManager.instance != null && !string.IsNullOrEmpty(chestFlag))
        {
            FlagManager.instance.SetFlag(chestFlag);
        }

        onChestOpened?.Invoke();
    }

    private void SetOpenedState()
    {
        isOpened = true;
        if (spriteRenderer != null && openedSprite != null)
        {
            spriteRenderer.sprite = openedSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            playerInRange = true;
            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}
