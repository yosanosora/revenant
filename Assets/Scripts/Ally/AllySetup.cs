using UnityEngine;

public class AllySetup : MonoBehaviour
{
    public CharacterData data;
    public int initialLevel = 1;
    [HideInInspector] public Stats stats;

    void Awake()
    {
        if (data == null) 
        {
            Debug.LogError($"CharacterData belum di-assign di AllySetup pada prefab {gameObject.name}! Ini menyebabkan error pada Combat dan Level.");
            return;
        }

        stats = new Stats();
        stats.name = data.characterName;
        stats.baseHP = data.baseHP;
        stats.baseMana = data.baseMana;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;
        stats.level = initialLevel;

        HealthSystem health = GetComponent<HealthSystem>();
        if (health != null) health.Init(stats);

        Combat combat = GetComponent<Combat>();
        if (combat != null) combat.Init(stats);

        PlayerLevel level = GetComponent<PlayerLevel>();
        if (level != null) level.Init(stats);

        ManaSystem mana = GetComponent<ManaSystem>();
        if (mana != null) mana.Init(stats);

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
