using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryUI : MonoBehaviour
{
    private static InventoryUI instance;
    public static InventoryUI Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<InventoryUI>(FindObjectsInactive.Include);
            }
            return instance;
        }
    }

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
    public GameObject characterSlotPrefab;
    public Transform targetContainer;

    public bool IsTargetingMode { get; private set; }

    private InventoryItem selectedItem;
    private ItemSlotUI selectedSlot;

    private void Awake()
    {
        instance = this;
        IsTargetingMode = false;
    }

    private void OnEnable()
    {
        InventoryManager.OnInventoryChanged += RefreshInventory;
        ClearDetails();
        RefreshInventory();
    }

    private void OnDisable()
    {
        InventoryManager.OnInventoryChanged -= RefreshInventory;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private ItemSlotUI currentSelectedSlot;

    public void SelectItem(InventoryItem item, ItemSlotUI slot)
    {
        if (item == null || item.item == null)
            return;

        // Hapus highlight item sebelumnya
        if (currentSelectedSlot != null)
            currentSelectedSlot.SetSelected(false);

        // Simpan item & slot yang baru dipilih
        currentSelectedSlot = slot;
        if (currentSelectedSlot != null)
            currentSelectedSlot.SetSelected(true);

        selectedItem = item;
        selectedSlot = slot;

        // Update panel detail dengan null-checks untuk mencegah MissingReferenceException jika objek dihancurkan
        if (itemIcon != null)
        {
            itemIcon.sprite = item.item.icon;
            itemIcon.enabled = item.item.icon != null;
        }

        if (itemName != null)
            itemName.text = item.item.itemName;

        if (itemDescription != null)
            itemDescription.text = item.item.description;

        if (itemEffect != null)
        {
            if (item.item.healHP > 0 && item.item.healMP > 0)
                itemEffect.text = $"Heal HP +{item.item.healHP} & MP +{item.item.healMP}";
            else if (item.item.healHP > 0)
                itemEffect.text = "Heal HP +" + item.item.healHP;
            else if (item.item.healMP > 0)
                itemEffect.text = "Heal MP +" + item.item.healMP;
            else
                itemEffect.text = "-";
        }
    }

    public void ClearDetails()
    {
        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
        if (itemName != null)
        {
            itemName.text = "";
        }
        if (itemDescription != null)
        {
            itemDescription.text = "";
        }
        if (itemEffect != null)
        {
            itemEffect.text = "";
        }
        if (currentSelectedSlot != null)
        {
            currentSelectedSlot.SetSelected(false);
            currentSelectedSlot = null;
        }
        selectedItem = null;
        selectedSlot = null;
    }

    public void RefreshInventory()
    {
        if (InventoryManager.Instance == null)
            return;

        // Cek apakah item yang sedang dipilih masih ada di dalam tas pemain
        bool selectedItemExists = false;
        if (selectedItem != null && selectedItem.item != null)
        {
            foreach (var invItem in InventoryManager.Instance.items)
            {
                if (invItem != null && invItem.item == selectedItem.item && invItem.quantity > 0)
                {
                    selectedItemExists = true;
                    break;
                }
            }
        }

        // Jika item yang dipilih sudah habis/tidak ada, bersihkan panel detail
        if (!selectedItemExists)
        {
            ClearDetails();
        }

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
        if (contextMenu != null)
        {
            contextMenu.SetActive(true);
            RectTransform modal = contextMenu.GetComponent<RectTransform>();
            if (modal != null && slot != null)
            {
                modal.position = slot.position + new Vector3(0, -80f, 0);
            }
        }
    }

    public void HideContextMenu()
    {
        if (contextMenu != null)
        {
            contextMenu.SetActive(false);
        }
        selectedItem = null;
    }

    public void UseSelectedItem()
    {
        if (selectedItem == null)
            return;

        // Cek apakah ada companion di scene
        GameObject ally = GameObject.FindGameObjectWithTag("Ally");

        if (ally == null)
        {
            // Jika bermain sendiri (tidak ada companion), langsung gunakan pada Player
            if (contextMenu != null) contextMenu.SetActive(false);
            
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                HealthSystem targetHealth = playerObj.GetComponent<HealthSystem>();
                if (targetHealth != null)
                {
                    InventoryManager.Instance.UseItem(selectedItem, targetHealth);
                    RefreshInventory();
                }
            }
            selectedItem = null;
        }
        else
        {
            // Jika ada companion, masuk ke Targeting Mode
            IsTargetingMode = true;
            if (contextMenu != null) contextMenu.SetActive(false);
            
            if (targetSelectionPanel != null)
            {
                targetSelectionPanel.SetActive(true);
                RefreshTargetSelection();
            }
            else
            {
                Debug.LogWarning("Target Selection Panel belum di-assign di Inspector!");
            }
        }
    }

    public void RefreshTargetSelection()
    {
        if (targetContainer == null || characterSlotPrefab == null)
        {
            Debug.LogWarning("[InventoryUI] targetContainer atau characterSlotPrefab belum di-assign di Inspector!");
            return;
        }

        if (PartyManager.Instance == null)
        {
            Debug.LogWarning("[InventoryUI] PartyManager.Instance tidak ditemukan!");
            return;
        }

        // Hapus slot target lama
        foreach (Transform child in targetContainer)
        {
            Destroy(child.gameObject);
        }

        // Instansiasi slot target baru untuk setiap anggota party yang aktif
        foreach (var member in PartyManager.Instance.activeParty)
        {
            if (member == null) continue;

            GameObject slotObj = Instantiate(characterSlotPrefab, targetContainer);
            CharacterSlotUI slotUI = slotObj.GetComponent<CharacterSlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(member);
            }
        }
    }

    public void ApplyItemToTarget(HealthSystem targetHealth)
    {
        if (selectedItem == null || targetHealth == null)
            return;

        Debug.Log($"[InventoryUI] Menggunakan {selectedItem.item.itemName} ke target {targetHealth.gameObject.name}");
        InventoryManager.Instance.UseItem(selectedItem, targetHealth);
        
        RefreshInventory();
        CancelTargeting();
    }

    public void CancelTargeting()
    {
        IsTargetingMode = false;
        if (targetSelectionPanel != null)
            targetSelectionPanel.SetActive(false);
        selectedItem = null;
    }

    // Tetap pertahankan OnTargetSelected lama jika ada event UI lama yang mengarah ke sini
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
                ApplyItemToTarget(targetHealth);
            }
        }
    }

    private void Update()
    {
        if (!IsTargetingMode)
            return;

        // 1. Tombol ESC untuk membatalkan
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CancelTargeting();
            return;
        }

        // 2. Klik di luar panel untuk membatalkan
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null) return;

            var eventData = new PointerEventData(EventSystem.current);
            eventData.position = Input.mousePosition;
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            bool clickedOnPanel = false;
            foreach (var result in results)
            {
                if (targetSelectionPanel != null && 
                    (result.gameObject == targetSelectionPanel || result.gameObject.transform.IsChildOf(targetSelectionPanel.transform)))
                {
                    clickedOnPanel = true;
                    break;
                }
            }

            if (!clickedOnPanel)
            {
                CancelTargeting();
            }
        }
    }
}