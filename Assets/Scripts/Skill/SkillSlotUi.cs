using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SkillSlotUi : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private Image border;
    
    public int playerLevel = 1;

    private SkillData skill;

    private bool isHovered;
    private bool isSelected;
    private bool isLocked;

    public void SetSkill(SkillData newSkill)
    {
        skill = newSkill;

        icon.sprite = skill.icon;

        PlayerSetup ps = UnityEngine.Object.FindFirstObjectByType<PlayerSetup>();
        if (ps != null && ps.stats != null)
            playerLevel = ps.stats.level;

        isLocked = playerLevel < skill.requiredLevel;

        if (isLocked)
            icon.color = new Color(1, 1, 1, 0.4f);
        else
            icon.color = Color.white;

        SetBorderAlpha(0.3f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Always show detail so player can view info even if locked.
        SkillDetailUI.Instance.ShowSkill(skill);

        // Only select the slot if it's not locked.
        if (!isLocked)
            SkillUI.Instance.SelectSlot(this);
    }

    private void SetBorderAlpha(float alpha)
    {
        Color c = border.color;
        c.a = alpha;
        border.color = c;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isLocked)
            return;

        isHovered = true;

        transform.localScale = Vector3.one * 1.08f;

        SetBorderAlpha(1f);

        SkillUI.Instance.HoverSlot(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isLocked)
            return;

        isHovered = false;

        transform.localScale = Vector3.one;

        if (!isSelected)
            SetBorderAlpha(0.3f);

        SkillUI.Instance.ExitHover();
    }

    public void SetAlpha(float alpha)
    {
        Color c = icon.color;
        c.a = alpha;
        icon.color = c;

        Color b = border.color;
        b.a = alpha;
        border.color = b;
    }

    public bool IsLocked()
    {
        return isLocked;
    }

    public void SetSelected(bool value)
    {
        isSelected = value;

        if (isSelected)
            SetBorderAlpha(1f);
        else
            SetBorderAlpha(0.3f);
    }
}