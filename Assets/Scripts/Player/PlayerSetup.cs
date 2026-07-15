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