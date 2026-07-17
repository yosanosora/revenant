using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SkillCaster : MonoBehaviour
{
    [System.Serializable]
    public class CharacterSkill
    {
        public SkillData skillData;
        [HideInInspector] public float currentCooldown = 0f;
    }

    [Header("Assigned Skills (Set in Inspector)")]
    [Tooltip("Slot 1 (Index 0) is usually the Ultimate")]
    public List<CharacterSkill> skills = new List<CharacterSkill>(4);

    public bool isPlayer = false;
    
    [HideInInspector]
    public bool isCasting = false;

    private Animator anim;
    private ManaSystem mana;
    private HealthSystem health;
    private Combat combat;
    private Stats stats;
    private PlayerLevel levelSystem;

    // Untuk Enemy/Boss yang mungkin menggunakan ini
    private EnemySetup enemySetup;

    // Untuk menyimpan data skill yang sedang dieksekusi menunggu Animation Event
    private string pendingSkillName = "";
    private float pendingSkillDamage = 0f;

    public void Init(Stats s)
    {
        stats = s;
    }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        mana = GetComponent<ManaSystem>();
        health = GetComponent<HealthSystem>();
        combat = GetComponent<Combat>();
        levelSystem = GetComponent<PlayerLevel>();
        enemySetup = GetComponent<EnemySetup>();
    }

    private void Update()
    {
        // Reduce cooldowns
        foreach (var slot in skills)
        {
            if (slot.currentCooldown > 0)
            {
                slot.currentCooldown -= Time.deltaTime;
            }
        }

        // Handle Player Input
        if (isPlayer && health != null && health.currentHP > 0)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) TryCastSkill(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) TryCastSkill(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) TryCastSkill(2);
            if (Input.GetKeyDown(KeyCode.Alpha4)) TryCastSkill(3);
        }
    }

    public int GetCurrentLevel()
    {
        if (levelSystem != null) return stats.level;
        if (enemySetup != null) return enemySetup.GetLevel();
        return stats != null ? stats.level : 1;
    }

    public bool TryCastSkill(int index)
    {
        if (index < 0 || index >= skills.Count) return false;

        CharacterSkill slot = skills[index];
        if (slot.skillData == null) return false;

        // Cek Senjata (Hanya untuk Player)
        if (isPlayer)
        {
            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null && !pc.hasWeapon)
            {
                Debug.Log("Belum memiliki senjata, tidak bisa menggunakan skill!");
                return false;
            }
        }

        // Cek Level
        if (GetCurrentLevel() < slot.skillData.requiredLevel)
        {
            if (isPlayer) Debug.Log($"Level kurang untuk {slot.skillData.skillName} (Butuh Lv {slot.skillData.requiredLevel})");
            return false;
        }

        // Cek Cooldown
        if (slot.currentCooldown > 0)
        {
            if (isPlayer) Debug.Log($"{slot.skillData.skillName} masih CD ({slot.currentCooldown:F1}s)");
            return false;
        }

        // Cek Mana
        if (mana != null && mana.currentMana < slot.skillData.manaCost)
        {
            if (isPlayer) Debug.Log($"MP tidak cukup untuk {slot.skillData.skillName}");
            return false;
        }

        // Kurangi MP & Reset Cooldown
        if (mana != null) mana.ConsumeMana(slot.skillData.manaCost);
        slot.currentCooldown = slot.skillData.cooldown;

        // Panggil Logika Skill
        ExecuteSkillAction(slot.skillData.skillName, slot.skillData.GetDamage(GetCurrentLevel()), index);

        return true;
    }

    private void ExecuteSkillAction(string skillName, float baseDmg, int index)
    {
        Debug.Log($"{gameObject.name} mulai mempersiapkan {skillName}!");

        isCasting = true;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        
        // Simpan data skill ini untuk dieksekusi saat Animation Event terpanggil
        pendingSkillName = skillName;
        pendingSkillDamage = baseDmg;

        // Set Animasi Spesifik: Trigger "Skill1", "Skill2", "Skill3", atau "Skill4"
        if (anim != null)
        {
            anim.SetTrigger("Skill" + (index + 1));
        }
    }

    /// <summary>
    /// Fungsi ini dipanggil dari Animation Event. Bisa diisi String (e.g. "DashAttack") untuk aksi modular.
    /// </summary>
    public void OnSkillAnimationEvent(string actionType)
    {
        // Jika parameter string dikosongkan, gunakan nama skill lama sbg fallback
        string actionToExecute = string.IsNullOrEmpty(actionType) ? pendingSkillName : actionType;

        if (string.IsNullOrEmpty(actionToExecute)) return;

        Debug.Log($"[Animation Event] Mengeksekusi aksi: {actionToExecute}!");
        
        // Delegasikan ke Script Logika Fisiknya
        SkillActions.Execute(this, actionToExecute, pendingSkillDamage, stats, anim, combat);
        
        // Jika kita menggunakan fallback (actionType kosong), kosongkan pending agar tidak double
        if (string.IsNullOrEmpty(actionType))
        {
            pendingSkillName = "";
        }
    }

    /// <summary>
    /// Panggil di frame terakhir animasi skill (Animation Event) untuk melepas lock pergerakan.
    /// </summary>
    public void OnSkillAnimationEnd()
    {
        isCasting = false;
        pendingSkillName = "";
    }
}
