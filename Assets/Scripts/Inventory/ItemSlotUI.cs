using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, IPointerClickHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public Image itemPortrait;

    public Image border;
    public TMP_Text quantity;

    private bool isSelected;

    // Animasi Hover
    private void SetBorderAlpha(float alpha)
    {
        Color c = border.color;
        c.a = alpha;
        border.color = c;
    }

    private InventoryItem inventoryItem;

    private void Start()
    {
        SetBorderAlpha(0.5f);
    }

    public void Setup(InventoryItem item)
    {
        inventoryItem = item;

        itemPortrait.sprite = item.item.icon;
        quantity.text = item.quantity > 1 ? item.quantity.ToString() : "";
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;

        if (selected)
            SetBorderAlpha(1f);
        else
            SetBorderAlpha(0.3f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetBorderAlpha(1f); // 100%
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
            SetBorderAlpha(0.3f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventoryItem == null)
            return;

        if (InventoryUI.Instance == null)
        {
            Debug.LogWarning("[ItemSlotUI] InventoryUI.Instance tidak ditemukan atau sudah dihancurkan!");
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            InventoryUI.Instance.SelectItem(inventoryItem, this);

            // Kalau menu sedang terbuka, tutup
            InventoryUI.Instance.HideContextMenu();
        }

        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            InventoryUI.Instance.SelectItem(inventoryItem, this);
            InventoryUI.Instance.ShowContextMenu(GetComponent<RectTransform>());
        }
    }

    public void Refresh()
    {
        quantity.text = inventoryItem.quantity.ToString();

        if (inventoryItem.quantity <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void SetEmpty()
    {
        inventoryItem = null;

        itemPortrait.enabled = false;
        quantity.text = "";

        SetBorderAlpha(0.3f);
    }
}