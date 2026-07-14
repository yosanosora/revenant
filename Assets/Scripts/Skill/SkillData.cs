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

    public enum SkillState
    {
        Locked,
        Unlocked,
        Equipped
    }

    [HideInInspector]
    public SkillState state;

    [HideInInspector]
    public bool isUnlocked;

    [HideInInspector]
    public bool isEquipped;

    public int GetDamage(int playerLevel)
    {
        return baseDamage * playerLevel;
    }
}