using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnlockModalUI : MonoBehaviour
{
    private static UnlockModalUI instance;
    public static UnlockModalUI Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindInstance();
            }
            return instance;
        }
        private set => instance = value;
    }

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button unlockButton;
    [SerializeField] private TMP_Text unlockButtonText;

    private SkillData currentSkill;

    private RectTransform panelRect;
    private Canvas parentCanvas;
    private bool isOpen;

    private int playerLevel;

    private void Awake()
    {
        Instance = this;

        if (panel != null)
        {
            panelRect = panel.GetComponent<RectTransform>();
            panel.SetActive(false);
        }

        parentCanvas = GetComponentInParent<Canvas>();

        if (unlockButton != null)
            unlockButton.onClick.AddListener(UnlockSkill);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private static UnlockModalUI FindInstance()
    {
        var found = Object.FindObjectsOfType<UnlockModalUI>(true);
        return found != null && found.Length > 0 ? found[0] : null;
    }

    public void Show(SkillData skill)
    {
        currentSkill = skill;

        PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();

        if (ps != null && ps.stats != null)
            playerLevel = ps.stats.level;
        else
            playerLevel = 1;

        isOpen = true;

        if (panel != null)
            panel.SetActive(true);

        PositionPanel();

        bool unlocked = ps != null && ps.stats != null && ps.stats.unlockedSkills != null && ps.stats.unlockedSkills.Contains(skill)
                        || skill.isUnlocked;

        if (!unlocked)
        {
            if (playerLevel >= skill.requiredLevel)
            {
                unlockButtonText.text = "Unlock";
                unlockButton.interactable = true;
            }
            else
            {
                unlockButtonText.text = $"Required Lv {skill.requiredLevel}";
                unlockButton.interactable = false;
            }
        }
        else
        {
            if (skill.isEquipped)
            {
                unlockButtonText.text = "Unequip";
            }
            else
            {
                unlockButtonText.text = "Equip";
            }

            unlockButton.interactable = true;
        }
    }

    private void PositionPanel()
    {
        if (panelRect == null || parentCanvas == null)
        {
            panel.transform.position = Input.mousePosition;
            return;
        }

        RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();

        Camera cam = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : parentCanvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            Input.mousePosition,
            cam,
            out Vector2 localPos);

        // Posisi di samping kanan mouse
        localPos += new Vector2(20f, -100f);

        Vector2 min = canvasRect.rect.min + (panelRect.rect.size * panelRect.pivot);
        Vector2 max = canvasRect.rect.max - (panelRect.rect.size * (Vector2.one - panelRect.pivot));

        localPos.x = Mathf.Clamp(localPos.x, min.x, max.x);
        localPos.y = Mathf.Clamp(localPos.y, min.y, max.y);

        panelRect.anchoredPosition = localPos;
    }

    public void UnlockSkill()
    {
        PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();

        if (ps == null || ps.stats == null || currentSkill == null)
            return;

        if (ps.stats.unlockedSkills == null)
            ps.stats.unlockedSkills = new List<SkillData>();

        bool unlocked = ps.stats.unlockedSkills.Contains(currentSkill) || currentSkill.isUnlocked;

        // Unlock
        if (!unlocked)
        {
            if (playerLevel < currentSkill.requiredLevel)
                return;

            ps.stats.unlockedSkills.Add(currentSkill);
            currentSkill.isUnlocked = true;
            currentSkill.state = SkillData.SkillState.Unlocked;

            Debug.Log($"✓ {currentSkill.skillName} Unlocked!");
        }

        // Equip
        else
        {
            if (currentSkill.isEquipped)
            {
                currentSkill.isEquipped = false;
                currentSkill.state = SkillData.SkillState.Unlocked;

                Debug.Log($"✓ {currentSkill.skillName} Unequipped!");
            }
            else
            {
                foreach (var s in ps.stats.unlockedSkills)
                    s.isEquipped = false;

                currentSkill.isEquipped = true;
                currentSkill.state = SkillData.SkillState.Equipped;

                Debug.Log($"✓ {currentSkill.skillName} Equipped!");
            }
        }

        SkillUI.Instance?.Refresh();
        if (SkillUI.Instance == null)
        {
            var skillUI = FindFirstObjectByType<SkillUI>();
            if (skillUI != null)
                skillUI.Refresh();
        }

        Close();
    }

    public void Close()
    {
        isOpen = false;

        if (panel != null)
            panel.SetActive(false);
    }

    private void Update()
    {
        if (!isOpen)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Camera cam = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : parentCanvas.worldCamera;

            if (!RectTransformUtility.RectangleContainsScreenPoint(
                panelRect,
                Input.mousePosition,
                cam))
            {
                Close();
            }
        }
    }
}