using UnityEngine;
using System.Collections.Generic;

public class SkillUI : MonoBehaviour
{
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private Transform skillGrid;
    [SerializeField] private SkillSlotUi skillSlotPrefab;
    public static SkillUI Instance;

    private List<SkillSlotUi> slots = new();

    private SkillSlotUi currentSelected;
    private SkillSlotUi currentHovered;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        Debug.Log("Jumlah Skill = " + skillManager.skills.Count);

        foreach (Transform child in skillGrid)
        {
            Destroy(child.gameObject);
        }

        slots.Clear();

        foreach (SkillData skill in skillManager.skills)
        {
            SkillSlotUi slot = Instantiate(skillSlotPrefab, skillGrid);

            slot.SetSkill(skill);

            slots.Add(slot);
        }
    }

    public void DimOtherSlots(SkillSlotUi current)
    {
        foreach (SkillSlotUi slot in slots)
        {
            if (slot == current)
                continue;

            slot.SetAlpha(0.35f);
        }
    }

    public void ResetSlotColor()
    {
        foreach (SkillSlotUi slot in slots)
        {
            slot.SetAlpha(1f);
        }
    }

    public void HoverSlot(SkillSlotUi hovered)
    {
        currentHovered = hovered;

        foreach (SkillSlotUi slot in slots)
        {
            if (slot == hovered)
            {
                slot.SetAlpha(1f);
            }
            else if (!slot.IsLocked())
            {
                slot.SetAlpha(0.35f);
            }
        }
    }

    public void ExitHover()
    {
        currentHovered = null;

        foreach (SkillSlotUi slot in slots)
        {
            if (slot.IsLocked())
                slot.SetAlpha(0.4f);
            else
                slot.SetAlpha(1f);
        }
    }

    public void SelectSlot(SkillSlotUi slot)
    {
        if (currentSelected != null)
            currentSelected.SetSelected(false);

        currentSelected = slot;

        currentSelected.SetSelected(true);
    }
}