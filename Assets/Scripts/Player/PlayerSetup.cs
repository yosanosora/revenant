using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public CharacterData data;
    public Stats stats;

    void Awake()
    {
        stats = new Stats();

        stats.name = data.characterName;
        stats.baseHP = data.baseHP;
        stats.baseMana = data.baseMana;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;
        stats.level = 10;

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
        GetComponent<PlayerLevel>().Init(stats);
        GetComponent<ManaSystem>().Init(stats);
    }
}