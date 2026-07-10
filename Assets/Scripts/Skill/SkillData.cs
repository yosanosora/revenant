using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Game/Skill")]
public class SkillData : ScriptableObject
{
    [Header("Basic Information")]
    public string skillName;
    public Sprite icon;

    [TextArea]
    public string description;

    [Header("Combat")]
    public int baseDamage;
    public int manaCost;
    public float cooldown;

    [Header("Skill")]
    public SkillType skillType;
    public int requiredLevel;

    public int GetDamage(int playerLevel)
    {
        return baseDamage * playerLevel;
    }
}