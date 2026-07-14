using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("Inventory")]
    public Transform itemGrid;
    public GameObject itemSlotPrefab;

    [Header("Detail")]
    public Image itemIcon;
    public TMP_Text itemName;
    public TMP_Text itemDescription;
    public TMP_Text itemEffect;

    [Header("Context Menu")]
    public GameObject contextMenu;

    [Header("Target Selection")]
    public GameObject targetSelectionPanel;

    private InventoryItem selectedItem;
    private ItemSlotUI selectedSlot;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        RefreshInventory();
    }

    private ItemSlotUI currentSelectedSlot;

    public void SelectItem(InventoryItem item, ItemSlotUI slot)
    {
        // Hapus highlight item sebelumnya
        if (currentSelectedSlot != null)
            currentSelectedSlot.SetSelected(false);

        // Simpan item & slot yang baru dipilih
        currentSelectedSlot = slot;
        currentSelectedSlot.SetSelected(true);

        selectedItem = item;
        selectedSlot = slot;

        // Update panel detail
        itemIcon.sprite = item.item.icon;
        itemName.text = item.item.itemName;
        itemDescription.text = item.item.description;

        if (item.item.healHP > 0)
            itemEffect.text = "Heal HP +" + item.item.healHP;
        else if (item.item.healMP > 0)
            itemEffect.text = "Heal MP +" + item.item.healMP;
        else
            itemEffect.text = "-";
    }

    public void RefreshInventory()
    {
        foreach (Transform child in itemGrid)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < InventoryManager.Instance.maxSlots; i++)
        {
            GameObject slot = Instantiate(itemSlotPrefab, itemGrid);

            ItemSlotUI slotUI = slot.GetComponent<ItemSlotUI>();

            if (i < InventoryManager.Instance.items.Count)
            {
                slotUI.Setup(InventoryManager.Instance.items[i]);
            }
            else
            {
                slotUI.SetEmpty();
            }
        }
    }

    public void ShowContextMenu(RectTransform slot)
    {
        contextMenu.SetActive(true);

        RectTransform modal = contextMenu.GetComponent<RectTransform>();

        modal.position = slot.position + new Vector3(0, -80f, 0);
    }

    public void HideContextMenu()
    {
        contextMenu.SetActive(false);
        selectedItem = null;
    }

    public void UseSelectedItem()
    {
        if (selectedItem == null)
            return;

        // Buka panel pemilihan target (Lugh/Ally)
        if (targetSelectionPanel != null)
        {
            HideContextMenu();
            targetSelectionPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Target Selection Panel belum di-assign di Inspector!");
        }
    }

    public void OnTargetSelected(bool isPlayer)
    {
        if (selectedItem == null) return;

        string tagToSearch = isPlayer ? "Player" : "Ally";
        GameObject targetObj = GameObject.FindGameObjectWithTag(tagToSearch);

        if (targetObj != null)
        {
            HealthSystem targetHealth = targetObj.GetComponent<HealthSystem>();
            if (targetHealth != null)
            {
                InventoryManager.Instance.UseItem(selectedItem, targetHealth);
                RefreshInventory();
            }
        }
        else
        {
            Debug.LogWarning("Karakter tidak ditemukan di scene ini!");
        }

        if (targetSelectionPanel != null) targetSelectionPanel.SetActive(false);
        selectedItem = null;
    }
}