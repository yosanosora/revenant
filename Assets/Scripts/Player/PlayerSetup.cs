using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public CharacterData data;
    public Stats stats;

    void Awake()
    {
        stats = new Stats();

        stats.baseHP = data.baseHP;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;
        stats.level = 1;

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
        GetComponent<PlayerLevel>().Init(stats);
    }
}