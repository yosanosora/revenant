using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MerchantItemSlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text itemNameText;
    public TMP_Text itemPriceText;

    private ItemData itemData;
    private InventoryItem inventoryItem;
    private Image backgroundImage;
    private Color originalColor;
    private bool isSelected = false;

    private void Awake()
    {
        backgroundImage = GetComponent<Image>();
        if (backgroundImage != null)
        {
            originalColor = backgroundImage.color;
        }
    }

    public void Setup(ItemData item)
    {
        itemData = item;
        inventoryItem = null;

        if (itemNameText != null) itemNameText.text = item.itemName;
        if (itemPriceText != null) itemPriceText.text = item.buyPrice.ToString("N0") + " G";

        SetSelected(false);
    }

    public void Setup(InventoryItem invItem)
    {
        inventoryItem = invItem;
        itemData = invItem.item;

        if (itemNameText != null)
        {
            itemNameText.text = invItem.quantity > 1 
                ? $"{invItem.item.itemName} x{invItem.quantity}" 
                : invItem.item.itemName;
        }
        if (itemPriceText != null) 
        {
            itemPriceText.text = invItem.item.sellPrice.ToString("N0") + " G";
        }

        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (backgroundImage != null)
        {
            // Highlight kuning keemasan premium ketika dipilih
            backgroundImage.color = selected ? new Color(1f, 0.85f, 0.4f, 0.7f) : originalColor;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (itemData == null) return;

        if (MerchantShopUI.Instance != null)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                // Klik Kiri: Hanya untuk preview/detail
                if (inventoryItem != null)
                {
                    MerchantShopUI.Instance.SelectInventoryItem(inventoryItem, this);
                }
                else
                {
                    MerchantShopUI.Instance.SelectItem(itemData, this);
                }
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                // Klik Kanan: Pilih barang lalu langsung tampilkan Modal Konfirmasi Beli/Jual
                if (inventoryItem != null)
                {
                    MerchantShopUI.Instance.SelectInventoryItem(inventoryItem, this);
                }
                else
                {
                    MerchantShopUI.Instance.SelectItem(itemData, this);
                }

                MerchantShopUI.Instance.ShowConfirmModal(GetComponent<RectTransform>());
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isSelected) return;

        if (backgroundImage != null)
        {
            // Highlight putih transparan saat disorot mouse
            backgroundImage.color = new Color(1f, 1f, 1f, 0.2f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isSelected) return;

        if (backgroundImage != null)
        {
            backgroundImage.color = originalColor;
        }
    }
}
