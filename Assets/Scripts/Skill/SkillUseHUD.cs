using UnityEngine;

public class SkillUseHUD : MonoBehaviour
{
    public static SkillUseHUD Instance { get; private set; }

    [Header("UI Grid Settings")]
    [Tooltip("Grid Layout Group tempat prefab slot skill di-instantiate.")]
    public Transform skillGrid;
    
    [Tooltip("Prefab slot skill (yang memiliki script SkillUseSlotUI).")]
    public GameObject slotPrefab;

    private int lastCheckedLevel = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Jalankan inisialisasi awal
        UpdateHUD();
    }

    private void Update()
    {
        if (PlayerSetup.instance == null || PlayerSetup.instance.stats == null) return;

        // Jika level pemain berubah, update HUD secara otomatis
        int currentLevel = PlayerSetup.instance.stats.level;
        if (currentLevel != lastCheckedLevel)
        {
            lastCheckedLevel = currentLevel;
            UpdateHUD();
        }
    }

    public void UpdateHUD()
    {
        if (PlayerSetup.instance == null || PlayerSetup.instance.stats == null) return;

        int playerLevel = PlayerSetup.instance.stats.level;
        
        // 1. Auto-unlock skill yang levelnya sudah mencukupi
        AutoUnlockSkills(playerLevel);

        // 2. Rebuild grid UI slot skill
        RebuildSkillGrid();
    }

    private void AutoUnlockSkills(int level)
    {
        if (SkillManager.Instance == null) return;

        foreach (var skill in SkillManager.Instance.skills)
        {
            if (skill == null) continue;

            // Jika level player sudah mencapai level minimal yang dibutuhkan
            if (level >= skill.requiredLevel)
            {
                if (!skill.isUnlocked)
                {
                    // Unlocked dan otomatis Equipped/Bisa digunakan langsung saat pertama kali terbuka
                    skill.isUnlocked = true;
                    skill.isEquipped = true;
                    skill.state = SkillData.SkillState.Equipped;
                }

                // Sync ke stats PlayerSetup jika ada
                PlayerSetup ps = PlayerSetup.instance;
                if (ps != null && ps.stats != null)
                {
                    if (ps.stats.unlockedSkills == null)
                    {
                        ps.stats.unlockedSkills = new System.Collections.Generic.List<SkillData>();
                    }
                    if (!ps.stats.unlockedSkills.Contains(skill))
                    {
                        ps.stats.unlockedSkills.Add(skill);
                    }
                }
            }
        }
    }

    private void RebuildSkillGrid()
    {
        if (skillGrid == null || slotPrefab == null || SkillManager.Instance == null) return;

        // Bersihkan grid lama
        foreach (Transform child in skillGrid)
        {
            Destroy(child.gameObject);
        }

        // Tampilkan semua skill yang sudah terbuka dan dalam keadaan EQUIPPED (dilengkapi)
        int index = 0;
        foreach (var skill in SkillManager.Instance.skills)
        {
            if (skill == null || !skill.isUnlocked || !skill.isEquipped) continue;

            GameObject slotObj = Instantiate(slotPrefab, skillGrid);
            SkillUseSlotUI slotUI = slotObj.GetComponent<SkillUseSlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(skill, index);
                index++;
            }
        }
    }
}
