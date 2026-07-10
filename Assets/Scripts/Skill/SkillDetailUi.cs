using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillDetailUI : MonoBehaviour
{
    public static SkillDetailUI Instance;

    [Header("UI")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text skillName;
    [SerializeField] private TMP_Text baseDamage;
    [SerializeField] private TMP_Text manaCost;
    [SerializeField] private TMP_Text type;
    [SerializeField] private TMP_Text requirement;
    [SerializeField] private TMP_Text description;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowSkill(SkillData skill)
    {
        icon.sprite = skill.icon;

        skillName.text = skill.skillName;
        int playerLevel = 1;
        PlayerSetup ps = UnityEngine.Object.FindFirstObjectByType<PlayerSetup>();
        if (ps != null && ps.stats != null)
            playerLevel = ps.stats.level;

        baseDamage.text = $"{skill.baseDamage} * {playerLevel}";
        manaCost.text = skill.manaCost.ToString();
        type.text = skill.skillType.ToString();
        requirement.text = "Lv " + skill.requiredLevel;
        description.text = skill.description;
    }
}