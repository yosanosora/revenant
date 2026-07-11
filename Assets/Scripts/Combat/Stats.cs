using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Stats
{
    public float baseHP;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;

    public int level = 1;

    private float hpGrowth = 10f;
    private float atkGrowth = 2f;
    private float defGrowth = 1.5f;
    private float spdGrowth = 0.5f;

    public List<SkillData> unlockedSkills = new();

    public float MaxHP => baseHP + (level * hpGrowth);
    public float Attack => baseAttack + (level * atkGrowth);
    public float Defense => baseDefense + (level * defGrowth);
    public float Speed => baseSpeed + (level * spdGrowth);
}