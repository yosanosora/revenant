using UnityEngine;

public class EnemySetup : MonoBehaviour
{
    public EnemyData data;
    private Stats stats;

    public int minLevel;
    public int maxLevel;
    public bool isBoss;
    public int fixedLevel;

    public int GetLevel()
    {
        return stats.level;
    }

    public bool IsBoss()
    {
        return isBoss;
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
        else
            stats.level = Random.Range(minLevel, maxLevel + 1);

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
    }
}