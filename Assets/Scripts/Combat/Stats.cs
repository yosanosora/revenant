using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Stats
{
    public string name;
    public float baseHP;
    public float baseMana;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;

    public int level = 1;

    private float hpGrowth = 10f;
    private float manaGrowth = 5f;
    private float atkGrowth = 2f;
    private float defGrowth = 1.5f;
    private float spdGrowth = 0.2f;

    public List<SkillData> unlockedSkills = new();

    [HideInInspector] public float buffAttack = 0f;
    [HideInInspector] public float buffDefense = 0f;

    public float MaxHP => baseHP + (level * hpGrowth);
    public float MaxMana => baseMana + (level * manaGrowth);
    public float Attack => baseAttack + (level * atkGrowth) + buffAttack;
    public float Defense => baseDefense + (level * defGrowth) + buffDefense;
    public float Speed => baseSpeed + (level * spdGrowth);
}