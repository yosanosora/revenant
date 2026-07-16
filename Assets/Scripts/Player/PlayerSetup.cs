using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public CharacterData data;
    public Stats stats;

    [Header("Debug / Cheat Mode")]
    public bool enableCheatMode = false;

    public static PlayerSetup instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(transform.root.gameObject);
        }
        else if (instance != this)
        {
            Destroy(transform.root.gameObject);
            return;
        }

        stats = new Stats();

        if (data == null)
        {
            // Fallback 1: Coba cari dari PartyManager jika ada
            if (PartyManager.Instance != null && PartyManager.Instance.allDatabaseCharacters != null)
            {
                data = PartyManager.Instance.allDatabaseCharacters.Find(c => c != null && (c.name.Contains("Lugh") || c.characterName.Contains("Lugh")));
            }
        }

        if (data == null)
        {
            // Fallback 2: Cari di semua objek memori yang termuat (sangat aman di build maupun editor)
            CharacterData[] allData = Resources.FindObjectsOfTypeAll<CharacterData>();
            foreach (var cd in allData)
            {
                if (cd != null && (cd.name == "Lugh" || cd.characterName == "Lugh"))
                {
                    data = cd;
                    Debug.Log($"[PlayerSetup] Berhasil me-load data Lugh via FindObjectsOfTypeAll: {cd.name}");
                    break;
                }
            }
        }

#if UNITY_EDITOR
        if (data == null)
        {
            // Fallback 3: Muat langsung dari path aset default (Editor-only fallback terkuat)
            data = UnityEditor.AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/ScriptableObjects/Characters/Lugh.asset");
            if (data != null)
            {
                Debug.Log("[PlayerSetup] Berhasil me-load data Lugh secara langsung dari path default Editor.");
            }
        }
#endif

        if (data == null)
        {
            Debug.LogError("[PlayerSetup] CharacterData 'data' is null! Pastikan data karakter sudah di-assign di Inspector pada Player prefab / instance.");
            return;
        }

        stats.name = data.characterName;
        stats.baseHP = data.baseHP;
        stats.baseMana = data.baseMana;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;
        
        if (enableCheatMode)
        {
            stats.level = 99;
        }
        else
        {
            stats.level = 1;
        }

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
        GetComponent<PlayerLevel>().Init(stats);
        GetComponent<ManaSystem>().Init(stats);
        
        SkillCaster sc = GetComponent<SkillCaster>();
        if (sc != null) sc.Init(stats);
    }

    public void LoadStats(Stats savedStats)
    {
        if (savedStats != null)
        {
            this.stats = savedStats;
        }
    }
}