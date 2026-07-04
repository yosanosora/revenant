using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    public TMP_Text goldText;

    private void Start()
    {
        InventoryManager.OnGoldChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        InventoryManager.OnGoldChanged -= Refresh;
    }

    public void Refresh()
    {
        if (goldText == null)
        {
            Debug.LogError("Gold Text belum diassign!");
            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager belum ada!");
            return;
        }

        goldText.text = InventoryManager.Instance.gold.ToString("N0");
    }
}