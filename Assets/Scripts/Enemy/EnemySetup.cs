using UnityEngine;

public class EnemySetup : MonoBehaviour
{
    public EnemyData data;
    public Stats stats { get; private set; }

    public int minLevel;
    public int maxLevel;
    public bool isBoss;
    public int fixedLevel;
    public bool isTutorial;
    public int tutorLevel;

    public int GetLevel()
    {
        return stats.level;
    }

    public bool IsBoss()
    {
        return isBoss;
    }

    public bool IsTutorial()
    {
        return isTutorial;
    }


    void Awake()
    {
        stats = new Stats();

        stats.name = data.enemyName;
        stats.baseHP = data.baseHP;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;

        if (isBoss)
            stats.level = fixedLevel;
        else if (isTutorial)
            stats.level = tutorLevel;    
        else
            stats.level = Random.Range(minLevel, maxLevel + 1);

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
        
        SkillCaster sc = GetComponent<SkillCaster>();
        if (sc != null) sc.Init(stats);
    }
}