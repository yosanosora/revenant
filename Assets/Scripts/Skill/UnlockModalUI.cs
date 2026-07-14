using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnlockModalUI : MonoBehaviour
{
    public static UnlockModalUI Instance;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button unlockButton;
    [SerializeField] private TMP_Text unlockButtonText;

    private SkillData currentSkill;

    private RectTransform panelRect;
    private Canvas parentCanvas;
    private bool isOpen;

    private int playerLevel;
    private bool isProcessingAction = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[UnlockModalUI] Duplicate instance detected on GameObject: {gameObject.name}. Destroying duplicate component.");
            Destroy(this);
            return;
        }
        Instance = this;

        if (panel != null)
        {
            panelRect = panel.GetComponent<RectTransform>();
            panel.SetActive(false);
        }

        parentCanvas = GetComponentInParent<Canvas>();

        if (unlockButton != null)
        {
            // Remove listener first to avoid double registration in case it's registered elsewhere
            unlockButton.onClick.RemoveListener(UnlockSkill);
            unlockButton.onClick.AddListener(UnlockSkill);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Show(SkillData skill)
    {
        currentSkill = skill;
        isProcessingAction = false;

        PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();

        // Use test level from SkillManager if provided (>=0), otherwise fallback to real stats.
        if (SkillManager.Instance != null && SkillManager.Instance.testPlayerLevel >= 0)
        {
            playerLevel = SkillManager.Instance.testPlayerLevel;
            Debug.Log($"[UnlockModalUI] Using test player level {playerLevel} from SkillManager.");
        }
        else if (ps != null && ps.stats != null)
        {
            playerLevel = ps.stats.level;
        }
        else
        {
            playerLevel = 20; // fallback default
        }

        isOpen = true;

        if (panel != null)
            panel.SetActive(true);

        PositionPanel();

        bool unlocked = skill.isUnlocked;
        if (!unlocked && ps != null && ps.stats != null && ps.stats.unlockedSkills != null)
            unlocked = ps.stats.unlockedSkills.Contains(skill);
        Debug.Log($"[UnlockModalUI] Show: {skill.skillName} | isUnlocked={skill.isUnlocked}, isEquipped={skill.isEquipped}, state={skill.state}, unlocked(eval)={unlocked} | ID={skill.GetInstanceID()}");
        // Existing button setup logic follows
        if (!unlocked)
        {
            if (playerLevel >= skill.requiredLevel)
            {
                unlockButtonText.text = "Unlock";
                unlockButton.interactable = true;
                Debug.Log("Unlock button enabled for skill " + skill.skillName);
            }
            else
            {
                unlockButtonText.text = $"Required Lv {skill.requiredLevel}";
                unlockButton.interactable = false;
                Debug.Log("Unlock button disabled (level too low) for skill " + skill.skillName);
            }
        }
        else
        {
            if (skill.isEquipped)
            {
                unlockButtonText.text = "Unequip";
                unlockButton.interactable = true;
            }
            else
            {
                // Count currently equipped skills
                int equippedCount = 0;
                if (SkillManager.Instance != null)
                {
                    foreach (var s in SkillManager.Instance.skills)
                    {
                        if (s.isEquipped) equippedCount++;
                    }
                }

                if (equippedCount >= SkillManager.MAX_EQUIPPED_SKILLS)
                {
                    unlockButtonText.text = $"Max Equipped ({SkillManager.MAX_EQUIPPED_SKILLS}/{SkillManager.MAX_EQUIPPED_SKILLS})";
                    unlockButton.interactable = false;
                }
                else
                {
                    unlockButtonText.text = $"Equip ({equippedCount}/{SkillManager.MAX_EQUIPPED_SKILLS})";
                    unlockButton.interactable = true;
                }
            }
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
        if (isProcessingAction)
        {
            Debug.LogWarning("[UnlockModalUI] UnlockSkill ignored: Already processing an action!");
            return;
        }

        if (currentSkill == null)
        {
            Debug.LogWarning("[UnlockModalUI] UnlockSkill failed: currentSkill is null!");
            return;
        }

        isProcessingAction = true;

        Debug.Log($"[UnlockModalUI] Attempting action on {currentSkill.skillName}");

        // Find the main reference in SkillManager to update
        SkillData targetSkill = currentSkill;
        if (SkillManager.Instance != null)
        {
            var found = SkillManager.Instance.skills.Find(s => s.skillName == currentSkill.skillName);
            if (found != null)
            {
                targetSkill = found;
            }
        }

        PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();
        bool isAlreadyUnlocked = targetSkill.isUnlocked;

        // Check if unlocked via PlayerSetup stats
        if (!isAlreadyUnlocked && ps != null && ps.stats != null && ps.stats.unlockedSkills != null)
        {
            isAlreadyUnlocked = ps.stats.unlockedSkills.Contains(targetSkill);
        }

        // --- LOGIC 1: UNLOCK ---
        if (!isAlreadyUnlocked)
        {
            if (playerLevel < targetSkill.requiredLevel)
            {
                Debug.LogWarning($"[UnlockModalUI] Level too low! Required: {targetSkill.requiredLevel}, Player: {playerLevel}");
                return;
            }

            targetSkill.isUnlocked = true;
            targetSkill.state = SkillData.SkillState.Unlocked;

            // Sync to PlayerSetup list
            if (ps != null && ps.stats != null)
            {
                if (ps.stats.unlockedSkills == null)
                    ps.stats.unlockedSkills = new List<SkillData>();

                if (!ps.stats.unlockedSkills.Contains(targetSkill))
                    ps.stats.unlockedSkills.Add(targetSkill);
            }

            Debug.Log($"[UnlockModalUI] Successfully UNLOCKED: {targetSkill.skillName}");
        }
        // --- LOGIC 2: EQUIP / UNEQUIP ---
        else
        {
            if (targetSkill.isEquipped)
            {
                // UNEQUIP
                targetSkill.isEquipped = false;
                targetSkill.state = SkillData.SkillState.Unlocked;
                Debug.Log($"[UnlockModalUI] Successfully UNEQUIPPED: {targetSkill.skillName}");
            }
            else
            {
                // EQUIP (Max 3 skills check)
                int equippedCount = 0;
                if (SkillManager.Instance != null)
                {
                    foreach (var s in SkillManager.Instance.skills)
                    {
                        if (s.isEquipped) equippedCount++;
                    }
                }

                if (equippedCount >= SkillManager.MAX_EQUIPPED_SKILLS)
                {
                    Debug.LogWarning($"[UnlockModalUI] Cannot equip: Already at max equipped skills limit ({SkillManager.MAX_EQUIPPED_SKILLS})!");
                    return;
                }

                targetSkill.isEquipped = true;
                targetSkill.state = SkillData.SkillState.Equipped;
                Debug.Log($"[UnlockModalUI] Successfully EQUIPPED: {targetSkill.skillName}");
            }
        }

        // --- REFRESH UI ---
        if (SkillUI.Instance != null)
        {
            SkillUI.Instance.Refresh();
        }
        else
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
            // Use EventSystem raycast to accurately check if click hit the panel or any of its children
            var eventData = new PointerEventData(EventSystem.current);
            eventData.position = Input.mousePosition;
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            bool clickedOnPanel = false;
            foreach (var result in results)
            {
                // Check if the hit object is the panel itself or any child of the panel
                if (panel != null && (result.gameObject == panel || result.gameObject.transform.IsChildOf(panel.transform)))
                {
                    clickedOnPanel = true;
                    break;
                }
            }

            if (!clickedOnPanel)
            {
                Debug.Log("[UnlockModalUI] Click outside panel detected, closing modal.");
                Close();
            }
        }
    }
}