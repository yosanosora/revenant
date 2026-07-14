using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance;

    // --------- TESTING HELPERS ---------
    // Set to a positive value to override the real player level for UI testing.
    // -1 means use the actual player stats.
    public int testPlayerLevel = -1;

    [ContextMenu("Set Test Player Level to 15")]
    public void SetTestLevelTo15()
    {
        testPlayerLevel = 15;
        Debug.Log($"[SkillManager] Test player level set to {testPlayerLevel}");
    }

    [ContextMenu("Clear Test Player Level")]
    public void ClearTestLevel()
    {
        testPlayerLevel = -1;
        Debug.Log("[SkillManager] Test player level cleared, using real stats again.");
    }

    // --------- EQUIP SETTINGS ---------
    // Maximum number of skills that can be equipped at once (hero has 3 skill slots)
    public const int MAX_EQUIPPED_SKILLS = 3;

    public List<SkillData> skills = new();

    /// Returns how many skills are currently equipped.
    public int GetEquippedCount()
    {
        int count = 0;
        foreach (var s in skills)
        {
            if (s.isEquipped) count++;
        }
        return count;
    }

    /// Returns a list of currently equipped skills.
    public List<SkillData> GetEquippedSkills()
    {
        var equipped = new List<SkillData>();
        foreach (var s in skills)
        {
            if (s.isEquipped) equipped.Add(s);
        }
        return equipped;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Reset all skill runtime state when the game starts.
            // ScriptableObject changes persist between play sessions in the editor,
            // so we must reset isUnlocked/isEquipped/state to default values.
            ResetAllSkillStates();
        }
        else
            Destroy(gameObject);
    }

    /// Resets all skills to their default locked state.
    /// Call this at game start to prevent stale state from previous play sessions.
    public void ResetAllSkillStates()
    {
        foreach (var s in skills)
        {
            if (s == null) continue;
            s.isUnlocked = false;
            s.isEquipped = false;
            s.state = SkillData.SkillState.Locked;
        }
        Debug.Log($"[SkillManager] Reset {skills.Count} skills to Locked state.");
    }

    // DEBUG: Print all skill data to console
    [ContextMenu("Debug Print Skills")]
    public void DebugPrintSkills()
    {
        if (skills == null)
        {
            Debug.LogWarning("SkillManager.skills is null");
            return;
        }
        Debug.Log($"SkillManager has {skills.Count} skills.");
        foreach (var s in skills)
        {
            string state = $"Name={s.skillName}, RequiredLv={s.requiredLevel}, Unlocked={s.isUnlocked}, Equipped={s.isEquipped}, State={s.state}";
            Debug.Log(state);
        }
    }
}