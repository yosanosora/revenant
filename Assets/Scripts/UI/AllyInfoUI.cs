using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AllyInfoUI : MonoBehaviour
{
    [Header("Target Ally")]
    [Tooltip("Nama karakter Ally sesuai dengan CharacterData-nya (contoh: 'Alden')")]
    public string targetAllyName;

    [Header("UI Elements")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;
    public GameObject uiPanel; // Opsional: Panel keseluruhan agar bisa disembunyikan jika ally tidak aktif

    private AllySetup targetAlly;
    private HealthSystem healthSystem;
    private ManaSystem manaSystem;
    private PlayerLevel levelSystem;

    void Start()
    {
        FindAlly();
    }

    void Update()
    {
        // Jika belum ketemu, terus cari (mungkin ally baru muncul)
        if (targetAlly == null)
        {
            FindAlly();
        }

        if (targetAlly != null && targetAlly.gameObject.activeInHierarchy)
        {
            if (uiPanel != null && !uiPanel.activeSelf) uiPanel.SetActive(true);

            if (nameText != null) nameText.text = targetAlly.stats.name;
            if (levelText != null && levelSystem != null) levelText.text = "Lv " + targetAlly.stats.level;
            
            if (hpText != null && healthSystem != null)
                hpText.text = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP)) + "/" + Mathf.RoundToInt(healthSystem.GetMaxHP());
            
            if (manaText != null && manaSystem != null)
                manaText.text = Mathf.RoundToInt(manaSystem.currentMana) + "/" + Mathf.RoundToInt(manaSystem.GetMaxMana());
        }
        else
        {
            // Sembunyikan UI jika ally mati atau tidak ada (flag belum aktif)
            if (uiPanel != null && uiPanel.activeSelf) uiPanel.SetActive(false);
        }
    }

    void FindAlly()
    {
        AllySetup[] allAllies = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        foreach (AllySetup ally in allAllies)
        {
            // Pastikan stat sudah di-init
            if (ally.stats != null && ally.stats.name == targetAllyName)
            {
                targetAlly = ally;
                healthSystem = ally.GetComponent<HealthSystem>();
                manaSystem = ally.GetComponent<ManaSystem>();
                levelSystem = ally.GetComponent<PlayerLevel>();
                return;
            }
        }
    }
}
