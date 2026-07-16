using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MerchantShopUI : MonoBehaviour
{
    public static MerchantShopUI Instance;

    [Header("UI Panels")]
    public GameObject shopPanel;
    public Transform itemGrid;
    public GameObject itemSlotPrefab;

    [Header("Trade Tabs")]
    public Button tabBuyButton;
    public Button tabSellButton;

    [Header("Player Info")]
    public TMP_Text playerGoldText;

    [Header("Action Button")]
    public Button buyButton; // Tombol aksi utama (Beli / Jual)
    public TMP_Text buyButtonText; // Teks tombol aksi

    [Header("Item Details")]
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text itemDescriptionText;

    [Header("Confirm Modal UI")]
    public GameObject confirmModal;
    public Button confirmActionButton;
    public TMP_Text confirmActionButtonText;
    public Button confirmCancelButton;

    private ItemData selectedItem;
    private InventoryItem selectedInventoryItem;
    private MerchantItemSlotUI selectedSlot;
    private List<MerchantItemSlotUI> spawnedSlots = new List<MerchantItemSlotUI>();
    private Merchant currentMerchant;
    private bool isBuyMode = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Event listener untuk tombol aksi beli/jual utama
        if (buyButton != null)
        {
            buyButton.onClick.RemoveListener(OnActionButtonClicked);
            buyButton.onClick.AddListener(OnActionButtonClicked);
        }

        // Event listener untuk tab navigasi
        if (tabBuyButton != null)
        {
            tabBuyButton.onClick.RemoveListener(SetBuyMode);
            tabBuyButton.onClick.AddListener(SetBuyMode);
        }

        if (tabSellButton != null)
        {
            tabSellButton.onClick.RemoveListener(SetSellMode);
            tabSellButton.onClick.AddListener(SetSellMode);
        }

        // Event listener untuk tombol di Confirm Modal
        if (confirmCancelButton != null)
        {
            confirmCancelButton.onClick.RemoveListener(CloseConfirmModal);
            confirmCancelButton.onClick.AddListener(CloseConfirmModal);
        }

        if (confirmActionButton != null)
        {
            confirmActionButton.onClick.RemoveListener(OnConfirmActionClicked);
            confirmActionButton.onClick.AddListener(OnConfirmActionClicked);
        }

        if (confirmModal != null)
        {
            confirmModal.SetActive(false);
        }

        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        InventoryManager.OnGoldChanged += RefreshGoldDisplay;
        InventoryManager.OnInventoryChanged += OnPlayerInventoryChanged;
    }

    private void OnDisable()
    {
        InventoryManager.OnGoldChanged -= RefreshGoldDisplay;
        InventoryManager.OnInventoryChanged -= OnPlayerInventoryChanged;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (shopPanel == null || !shopPanel.activeSelf) return;

        // 1. ESC untuk menutup toko jika confirm modal tidak aktif, atau menutup confirm modal jika ia aktif
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (confirmModal != null && confirmModal.activeSelf)
            {
                CloseConfirmModal();
            }
            else
            {
                CloseShop();
            }
            return;
        }

        // 2. Klik di luar Confirm Modal untuk menutup modal tersebut jika aktif
        if (confirmModal != null && confirmModal.activeSelf && Input.GetMouseButtonDown(0))
        {
            if (UnityEngine.EventSystems.EventSystem.current != null)
            {
                var eventData = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
                eventData.position = Input.mousePosition;
                var results = new List<UnityEngine.EventSystems.RaycastResult>();
                UnityEngine.EventSystems.EventSystem.current.RaycastAll(eventData, results);

                bool clickedOnModal = false;
                foreach (var result in results)
                {
                    if (result.gameObject == confirmModal || result.gameObject.transform.IsChildOf(confirmModal.transform))
                    {
                        clickedOnModal = true;
                        break;
                    }
                }

                if (!clickedOnModal)
                {
                    CloseConfirmModal();
                }
            }
        }
    }

    public void OpenShop(Merchant merchant)
    {
        gameObject.SetActive(true); // Aktifkan root parent panel (MerchantShopPanel)
        Debug.Log($"[MerchantShopUI] OpenShop dipanggil untuk merchant: {merchant?.merchantName}");
        if (merchant == null) return;
        currentMerchant = merchant;

        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
            
            // Log seluruh rantai parent untuk mendeteksi mana yang nonaktif
            Transform curr = shopPanel.transform;
            string pathLog = "";
            while (curr != null)
            {
                pathLog += $"{curr.name}(activeSelf={curr.gameObject.activeSelf}, activeInHierarchy={curr.gameObject.activeInHierarchy}) -> ";
                curr = curr.parent;
            }
            Debug.Log($"[MerchantShopUI] Parent Chain: {pathLog}");
        }
        else
        {
            Debug.LogError("[MerchantShopUI] shopPanel bernilai NULL di Inspector!");
        }

        if (confirmModal != null)
        {
            confirmModal.SetActive(false);
        }

        // Default ke mode Beli ketika pertama kali diajak bicara
        isBuyMode = true;
        UpdateTabButtonsVisual();

        RefreshGoldDisplay();
        RefreshItemsGrid();
        Debug.Log("[MerchantShopUI] OpenShop selesai diproses.");
    }

    public void SetBuyMode()
    {
        isBuyMode = true;
        UpdateTabButtonsVisual();
        RefreshItemsGrid();
    }

    public void SetSellMode()
    {
        isBuyMode = false;
        UpdateTabButtonsVisual();
        RefreshItemsGrid();
    }

    private void UpdateTabButtonsVisual()
    {
        // Tombol tab yang aktif dinonaktifkan kliknya (terlihat gelap/inactive state)
        if (tabBuyButton != null) tabBuyButton.interactable = !isBuyMode;
        if (tabSellButton != null) tabSellButton.interactable = isBuyMode;
    }

    private void OnPlayerInventoryChanged()
    {
        // Jika sedang di mode jual, refresh list barang milik player saat ada barang bertambah/berkurang
        if (!isBuyMode && shopPanel != null && shopPanel.activeSelf)
        {
            RefreshItemsGrid();
        }
    }

    public void RefreshItemsGrid()
    {
        ClearShopGrid();
        spawnedSlots.Clear();

        if (isBuyMode)
        {
            if (currentMerchant == null) return;

            // Render barang dagangan pedagang
            foreach (var item in currentMerchant.itemsForSale)
            {
                if (item == null) continue;

                GameObject slotObj = Instantiate(itemSlotPrefab, itemGrid);
                MerchantItemSlotUI slotUI = slotObj.GetComponent<MerchantItemSlotUI>();
                if (slotUI != null)
                {
                    slotUI.Setup(item);
                    spawnedSlots.Add(slotUI);
                }
            }

            // Pilih barang pertama secara default
            if (currentMerchant.itemsForSale.Count > 0 && spawnedSlots.Count > 0)
            {
                SelectItem(currentMerchant.itemsForSale[0], spawnedSlots[0]);
            }
            else
            {
                ClearDetails();
            }
        }
        else
        {
            if (InventoryManager.Instance == null) return;

            // Render seluruh barang di tas player
            var playerItems = InventoryManager.Instance.items;
            foreach (var invItem in playerItems)
            {
                if (invItem == null || invItem.item == null) continue;

                GameObject slotObj = Instantiate(itemSlotPrefab, itemGrid);
                MerchantItemSlotUI slotUI = slotObj.GetComponent<MerchantItemSlotUI>();
                if (slotUI != null)
                {
                    slotUI.Setup(invItem);
                    spawnedSlots.Add(slotUI);
                }
            }

            // Pilih barang pertama di tas secara default
            if (playerItems.Count > 0 && spawnedSlots.Count > 0)
            {
                SelectInventoryItem(playerItems[0], spawnedSlots[0]);
            }
            else
            {
                ClearDetails();
            }
        }
    }

    public void SelectItem(ItemData item, MerchantItemSlotUI slot)
    {
        selectedItem = item;
        selectedInventoryItem = null;

        // Reset highlight seluruh slot
        foreach (var s in spawnedSlots)
        {
            if (s != null) s.SetSelected(false);
        }

        selectedSlot = slot;
        if (selectedSlot != null)
        {
            selectedSlot.SetSelected(true);
        }

        // Tampilkan detail di panel kanan
        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = item.icon != null;
        }
        if (itemNameText != null) itemNameText.text = item.itemName;
        if (itemDescriptionText != null) itemDescriptionText.text = item.description;

        RefreshActionButtonState();
    }

    public void SelectInventoryItem(InventoryItem invItem, MerchantItemSlotUI slot)
    {
        if (invItem == null || invItem.item == null) return;

        selectedItem = invItem.item;
        selectedInventoryItem = invItem;

        // Reset highlight seluruh slot
        foreach (var s in spawnedSlots)
        {
            if (s != null) s.SetSelected(false);
        }

        selectedSlot = slot;
        if (selectedSlot != null)
        {
            selectedSlot.SetSelected(true);
        }

        // Tampilkan detail di panel kanan
        if (itemIcon != null)
        {
            itemIcon.sprite = invItem.item.icon;
            itemIcon.enabled = invItem.item.icon != null;
        }
        if (itemNameText != null) itemNameText.text = invItem.item.itemName;
        if (itemDescriptionText != null) itemDescriptionText.text = invItem.item.description;

        RefreshActionButtonState();
    }

    private void RefreshActionButtonState()
    {
        if (selectedItem == null || buyButton != null == false) return;

        if (InventoryManager.Instance != null)
        {
            if (isBuyMode)
            {
                bool canAfford = InventoryManager.Instance.gold >= selectedItem.buyPrice;
                buyButton.interactable = canAfford;

                if (buyButtonText != null)
                {
                    buyButtonText.text = canAfford ? $"Buy ({selectedItem.buyPrice} G)" : "Insufficient Gold";
                }
            }
            else
            {
                // Mode jual: Selalu aktif karena barang sudah terverifikasi ada di tas
                buyButton.interactable = true;

                if (buyButtonText != null)
                {
                    buyButtonText.text = $"Sell (+{selectedItem.sellPrice} G)";
                }
            }
        }
    }

    private void OnActionButtonClicked()
    {
        ShowConfirmModal();
    }

    private void BuySelectedItem()
    {
        if (selectedItem == null) return;

        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("[MerchantShopUI] InventoryManager tidak ditemukan!");
            return;
        }

        // Proses Pembelian
        if (InventoryManager.Instance.gold >= selectedItem.buyPrice)
        {
            if (InventoryManager.Instance.SpendGold(selectedItem.buyPrice))
            {
                InventoryManager.Instance.AddItem(selectedItem);
                Debug.Log($"[MerchantShopUI] Berhasil membeli {selectedItem.itemName} seharga {selectedItem.buyPrice} G!");
                
                if (SFXManager.instance != null)
                {
                    SFXManager.instance.PlaySFX("buy_item"); // Putar SFX beli barang
                }

                RefreshActionButtonState();
            }
        }
        else
        {
            Debug.LogWarning("[MerchantShopUI] Emas tidak cukup!");
        }
    }

    private void SellSelectedItem()
    {
        if (selectedItem == null || selectedInventoryItem == null) return;

        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("[MerchantShopUI] InventoryManager tidak ditemukan!");
            return;
        }

        // Proses Penjualan
        if (InventoryManager.Instance.HasItem(selectedInventoryItem))
        {
            int goldEarned = selectedItem.sellPrice;
            string itemName = selectedItem.itemName;

            // Hapus 1 buah item dari tas
            InventoryManager.Instance.RemoveItem(selectedInventoryItem, 1);

            // Tambahkan emas hasil penjualan ke dompet player
            InventoryManager.Instance.AddGold(goldEarned);

            Debug.Log($"[MerchantShopUI] Berhasil menjual {itemName} seharga {goldEarned} G!");

            if (SFXManager.instance != null)
            {
                SFXManager.instance.PlaySFX("sell_item"); // Putar SFX jual barang
            }

            // Setelah penjualan, list grid akan ter-refresh otomatis melalui event OnInventoryChanged.
        }
    }

    public void RefreshGoldDisplay()
    {
        if (playerGoldText != null && InventoryManager.Instance != null)
        {
            playerGoldText.text = InventoryManager.Instance.gold.ToString("N0") + " G";
        }
    }

    private void ClearShopGrid()
    {
        foreach (Transform child in itemGrid)
        {
            Destroy(child.gameObject);
        }
    }

    private void ClearDetails()
    {
        selectedItem = null;
        selectedInventoryItem = null;
        selectedSlot = null;

        if (itemIcon != null) itemIcon.enabled = false;
        if (itemNameText != null) itemNameText.text = "";
        if (itemDescriptionText != null) itemDescriptionText.text = "Pilih item untuk melihat detail.";
        if (buyButton != null) buyButton.interactable = false;
        if (buyButtonText != null) buyButtonText.text = "Action";
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
        if (confirmModal != null)
        {
            confirmModal.SetActive(false);
        }
        ClearDetails();
        gameObject.SetActive(false); // Nonaktifkan root parent panel (MerchantShopPanel)
    }

    public void ShowConfirmModal(RectTransform slot = null)
    {
        if (selectedItem == null) return;
        if (confirmModal == null) return;

        confirmModal.SetActive(true);

        RectTransform modalRT = confirmModal.GetComponent<RectTransform>();
        if (modalRT != null && slot != null)
        {
            // Ambil koordinat kursor mouse saat ini
            Vector3 mousePos = Input.mousePosition;
            // Posisikan sejajar horizontal dengan kursor (tidak di kanan/kiri) dan geser ke bawah sejauh 80 unit agar ada jarak
            modalRT.position = new Vector3(mousePos.x, mousePos.y - 80f, 0f);
        }

        if (isBuyMode)
        {
            if (confirmActionButtonText != null)
            {
                confirmActionButtonText.text = $"Buy ({selectedItem.buyPrice} G)";
            }
            if (confirmActionButton != null)
            {
                confirmActionButton.interactable = InventoryManager.Instance != null && 
                                                   InventoryManager.Instance.gold >= selectedItem.buyPrice;
            }
        }
        else
        {
            if (confirmActionButtonText != null)
            {
                confirmActionButtonText.text = $"Sell (+{selectedItem.sellPrice} G)";
            }
            if (confirmActionButton != null)
            {
                confirmActionButton.interactable = true;
            }
        }
    }

    public void CloseConfirmModal()
    {
        if (confirmModal != null)
        {
            confirmModal.SetActive(false);
        }
    }

    private void OnConfirmActionClicked()
    {
        if (isBuyMode)
        {
            BuySelectedItem();
        }
        else
        {
            SellSelectedItem();
        }
        CloseConfirmModal();
    }
}
