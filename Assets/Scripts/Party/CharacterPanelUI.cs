using UnityEngine;

public class CharacterPanelUI : MonoBehaviour
{
    [Header("UI Grid Settings")]
    [Tooltip("Parent container yang menampung slot karakter (biasanya memiliki Horizontal/Grid Layout Group)")]
    public Transform slotContainer;

    [Tooltip("Prefab slot karakter yang memiliki script CharacterSlotUI")]
    public GameObject slotPrefab;

    private void OnEnable()
    {
        // Hubungkan event ketika isi party berubah untuk memperbarui UI
        PartyManager.OnPartyChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        PartyManager.OnPartyChanged -= RefreshUI;
    }

    public void RefreshUI()
    {
        if (PartyManager.Instance == null)
        {
            Debug.LogWarning("PartyManager instance tidak ditemukan!");
            return;
        }

        if (slotContainer == null || slotPrefab == null)
        {
            Debug.LogWarning("Slot Container atau Slot Prefab belum di-assign di Inspector!");
            return;
        }

        // Hapus semua slot yang sudah ada sebelumnya
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }

        // Buat slot baru secara dinamis untuk setiap karakter yang aktif di party
        foreach (var member in PartyManager.Instance.activeParty)
        {
            if (member == null) continue;

            GameObject slotObj = Instantiate(slotPrefab, slotContainer);
            CharacterSlotUI slotUI = slotObj.GetComponent<CharacterSlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(member);
            }
            else
            {
                Debug.LogError($"Prefab slot {slotPrefab.name} tidak memiliki komponen CharacterSlotUI!");
            }
        }
    }
}
