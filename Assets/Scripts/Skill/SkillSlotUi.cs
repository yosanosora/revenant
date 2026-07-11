using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SkillSlotUi : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private Image border;

    [SerializeField] private Image stateIcon;

    [SerializeField] private Sprite lockIcon;
    [SerializeField] private Sprite unlockIcon;
    [SerializeField] private Sprite equippedIcon;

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

        bool isUnlocked = ps != null && ps.stats != null && ps.stats.unlockedSkills != null && ps.stats.unlockedSkills.Contains(skill)
                          || skill.isUnlocked;

        if (!isUnlocked)
        {
            if (playerLevel < skill.requiredLevel)
            {
                icon.color = new Color(1, 1, 1, 0.4f);

                if (stateIcon != null)
                {
                    stateIcon.enabled = true;
                    stateIcon.sprite = lockIcon;
                }
            }
            else
            {
                icon.color = Color.white;

                if (stateIcon != null)
                {
                    stateIcon.enabled = true;
                    stateIcon.sprite = unlockIcon;
                }
            }
        }
        else
        {
            icon.color = Color.white;

            if (skill.isEquipped)
            {
                if (stateIcon != null)
                {
                    stateIcon.enabled = true;
                    stateIcon.sprite = equippedIcon;
                }

                if (border != null)
                    border.color = Color.green;
            }
            else
            {
                if (stateIcon != null)
                    stateIcon.enabled = false;

                if (border != null)
                    border.color = Color.white;
            }
        }

        isLocked = !isUnlocked && (playerLevel < skill.requiredLevel);

        SetBorderAlpha(0.3f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            SkillDetailUI.Instance.ShowSkill(skill);

            if (!isLocked)
                SkillUI.Instance.SelectSlot(this);
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("Klik kanan");

            UnlockModalUI.Instance.Show(skill);
        }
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