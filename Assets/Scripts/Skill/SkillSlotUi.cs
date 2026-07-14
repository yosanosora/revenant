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

    private SkillData skill;

    private bool isSelected;
    private bool isLocked;

    public void SetSkill(SkillData newSkill)
    {
        skill = newSkill;

        icon.sprite = skill.icon;

        PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();

        bool unlocked = skill.isUnlocked;
        bool equipped = skill.isEquipped;

        if (ps != null && ps.stats != null)
        {
            unlocked |= ps.stats.unlockedSkills != null &&
                        ps.stats.unlockedSkills.Contains(skill);
        }

        isLocked = !unlocked;

        // RESET UI DULU
        border.color = Color.white;
        SetBorderAlpha(0.3f);

        stateIcon.enabled = true;

        if (!unlocked)
        {
            icon.color = new Color(1, 1, 1, 0.35f);
            stateIcon.sprite = lockIcon;
        }
        else if (equipped)
        {
            icon.color = Color.white;
            border.color = Color.green;
            SetBorderAlpha(1f);

            stateIcon.sprite = equippedIcon;
        }
        else
        {
            icon.color = Color.white;
            stateIcon.sprite = unlockIcon;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (SkillDetailUI.Instance != null)
                SkillDetailUI.Instance.ShowSkill(skill);
            else
                Debug.LogWarning("SkillDetailUI.Instance is null on left-click.");

            if (SkillUI.Instance != null)
            {
                SkillUI.Instance.SelectSlot(this);
            }
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("Klik kanan");

            if (UnlockModalUI.Instance != null)
                UnlockModalUI.Instance.Show(skill);
            else
                Debug.LogError("UnlockModalUI.Instance is null. Ensure UnlockModalUI GameObject exists in the scene.");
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

        transform.localScale = Vector3.one * 1.08f;

        SetBorderAlpha(1f);

        SkillUI.Instance?.HoverSlot(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isLocked)
            return;

        transform.localScale = Vector3.one;

        if (!isSelected)
            SetBorderAlpha(0.3f);

        SkillUI.Instance?.ExitHover();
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

    public void SetSelected(bool value)
    {
        isSelected = value;
        SetBorderAlpha(isSelected ? 1f : 0.3f);
    }

    public bool IsLocked()
    {
        return isLocked;
    }

    public void Refresh()
    {
        if (skill != null)
            SetSkill(skill);
    }

    public static void RefreshAll()
    {
        foreach (var slot in UnityEngine.Object.FindObjectsByType<SkillSlotUi>(FindObjectsSortMode.None))
        {
            slot.Refresh();
        }
    }
}