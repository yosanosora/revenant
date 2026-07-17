using System.Collections;
using UnityEngine;

public static class SkillActions
{
    // Layer mask standar untuk musuh
    private static LayerMask enemyLayer = LayerMask.GetMask("Enemy");

    public static void Execute(SkillCaster caster, string skillName, float damage, Stats stats, Animator anim, Combat combat)
    {
        switch (skillName)
        {
            // ================== MODULAR ACTIONS ==================
            case "MeleeHit":
                ApplyMeleeHit(caster.transform, damage, combat);
                break;
            case "MeleeHitStep":
                ApplyMeleeHit(caster.transform, damage, combat);
                if (caster.GetComponent<Rigidbody2D>() != null)
                {
                    float facingDir = Mathf.Sign(caster.transform.localScale.x);
                    caster.GetComponent<Rigidbody2D>().AddForce(new Vector2(facingDir * 300f, 0));
                }
                break;
            case "DashAttack":
                caster.StartCoroutine(DashLineAttackRoutine(caster.GetComponent<Rigidbody2D>(), caster.transform, damage, combat));
                break;
            case "AOEHit":
                ApplyAOEDamage(caster.transform, damage, 3f, combat);
                if (VFXManager.instance != null) VFXManager.instance.PlayHitVFX(caster.transform.position);
                break;
            case "HealParty":
                ApplyPartyHeal(damage);
                break;
            case "BuffPartyAttack":
                caster.StartCoroutine(BuffPartyRoutine(0.10f, 0f, 6f));
                break;
            case "BuffPartyDefense":
                caster.StartCoroutine(BuffPartyRoutine(0f, 0.10f, 6f));
                break;

            // ================== LUGH SKILLS (Legacy Fallback) ==================
            case "Azure Tempest":
                // 30 * Level, multi hit
                caster.StartCoroutine(AzureTempestRoutine(caster.transform, damage, combat));
                break;
            case "Whirlwind":
                // 10 * Level, AOE
                ApplyAOEDamage(caster.transform, damage, 3f, combat);
                if (VFXManager.instance != null) VFXManager.instance.PlayHitVFX(caster.transform.position); // Placeholder VFX
                break;
            case "Valor":
                // 10% Attack Buff for 6s
                caster.StartCoroutine(BuffRoutine(stats, 0.10f, 0f, 6f));
                break;
            case "Thrust":
                // 5 * Level, Line Dash
                caster.StartCoroutine(DashLineAttackRoutine(caster.GetComponent<Rigidbody2D>(), caster.transform, damage, combat));
                break;

            // ================== ALDEN SKILLS ==================
            case "Impact Thrust":
                // 25 * Level, Single Heavy Multi Hit
                caster.StartCoroutine(AzureTempestRoutine(caster.transform, damage, combat)); // Boleh pinjam rutin Azure
                break;
            case "Cleave":
                // 10 * Level, AOE Single Blow
                ApplyAOEDamage(caster.transform, damage, 3.5f, combat);
                break;
            case "Fortitude":
                // 10% Def Buff for 6s
                caster.StartCoroutine(BuffRoutine(stats, 0f, 0.10f, 6f));
                break;
            case "Power Swing":
                // 6 * Level, AOE Low CD
                ApplyAOEDamage(caster.transform, damage, 2.5f, combat);
                break;

            default:
                Debug.LogWarning($"Skill {skillName} belum memiliki logika fisik di SkillActions.cs!");
                break;
        }
    }

    // --- HELPER ROUTINES ---
 
    private static void ApplyAOEDamage(Transform casterPos, float damage, float radius, Combat combat)
    {
        Vector2 center = (Vector2)casterPos.position + new Vector2(0, 0.8f);
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(center, radius, enemyLayer);
        foreach (Collider2D enemy in hitEnemies)
        {
            HealthSystem enemyHP = enemy.GetComponent<HealthSystem>();
            if (enemyHP != null && enemyHP.currentHP > 0)
            {
                // Manipulasi Stats sementara untuk injeksi damage skill
                float oldAtk = combat.GetComponent<PlayerSetup>() != null ? combat.GetComponent<PlayerSetup>().stats.baseAttack : 0;
                
                // Panggil TakeDamage langsung, karena skill punya damage fixed berdasarkan (multiplier * level)
                enemyHP.TakeDamage(damage, Vector2.zero);
            }
        }
    }
 
    private static IEnumerator AzureTempestRoutine(Transform casterPos, float totalDamage, Combat combat)
    {
        // Misal 5 tebasan super cepat di area depan
        int hits = 5;
        float dmgPerHit = totalDamage / hits;
        
        for (int i = 0; i < hits; i++)
        {
            // BoxCast lurus ke depan
            float facingDir = Mathf.Sign(casterPos.localScale.x);
            Vector2 boxCenter = (Vector2)casterPos.position + new Vector2(facingDir * 1.5f, 0.8f);
            Collider2D[] enemies = Physics2D.OverlapBoxAll(boxCenter, new Vector2(3f, 2f), 0, enemyLayer);
            
            foreach(var e in enemies)
            {
                HealthSystem hp = e.GetComponent<HealthSystem>();
                if (hp != null) hp.TakeDamage(dmgPerHit, Vector2.zero);
            }
            yield return new WaitForSeconds(0.15f); // jeda tiap tebasan
        }
    }
 
    private static IEnumerator DashLineAttackRoutine(Rigidbody2D rb, Transform casterPos, float damage, Combat combat)
    {
        if (rb == null) yield break;
 
        float dashDuration = 0.2f;
        float dashSpeed = 15f;
        float timer = 0f;
        float facingDir = Mathf.Sign(casterPos.localScale.x);
 
        // Kumpulkan musuh yang tertabrak agar tidak double hit
        System.Collections.Generic.HashSet<Collider2D> alreadyHit = new();
 
        while (timer < dashDuration)
        {
            rb.linearVelocity = new Vector2(facingDir * dashSpeed, rb.linearVelocity.y);
            
            Vector2 boxCenter = (Vector2)casterPos.position + new Vector2(facingDir * 1.0f, 0.8f);
            Collider2D[] enemies = Physics2D.OverlapBoxAll(boxCenter, new Vector2(2.0f, 2.0f), 0, enemyLayer);
            foreach (var e in enemies)
            {
                if (!alreadyHit.Contains(e))
                {
                    HealthSystem hp = e.GetComponent<HealthSystem>();
                    if (hp != null) hp.TakeDamage(damage, new Vector2(facingDir * 5f, 0));
                    alreadyHit.Add(e);
                }
            }
 
            timer += Time.deltaTime;
            yield return null;
        }
 
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private static IEnumerator BuffRoutine(Stats stats, float attackPct, float defPct, float duration)
    {
        if (stats == null) yield break;

        float addedAtk = stats.Attack * attackPct;
        float addedDef = stats.Defense * defPct;

        stats.buffAttack += addedAtk;
        stats.buffDefense += addedDef;

        yield return new WaitForSeconds(duration);

        stats.buffAttack -= addedAtk;
        stats.buffDefense -= addedDef;
    }

    private static void ApplyMeleeHit(Transform casterPos, float damage, Combat combat)
    {
        float facingDir = Mathf.Sign(casterPos.localScale.x);
        Vector2 boxCenter = (Vector2)casterPos.position + new Vector2(facingDir * 1.5f, 0.8f);
        Collider2D[] enemies = Physics2D.OverlapBoxAll(boxCenter, new Vector2(3f, 2f), 0, enemyLayer);
        
        foreach(var e in enemies)
        {
            HealthSystem hp = e.GetComponent<HealthSystem>();
            if (hp != null) hp.TakeDamage(damage, new Vector2(facingDir * 3f, 0));
        }
    }

    private static void ApplyPartyHeal(float amount)
    {
        // Heal Player
        if (PlayerSetup.instance != null)
        {
            HealthSystem hp = PlayerSetup.instance.GetComponent<HealthSystem>();
            if (hp != null && hp.currentHP > 0) hp.Heal(amount);
        }

        // Heal Allies
        AllySetup[] allies = Object.FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        foreach (AllySetup ally in allies)
        {
            HealthSystem hp = ally.GetComponent<HealthSystem>();
            if (hp != null && hp.currentHP > 0) hp.Heal(amount);
        }
    }

    private static IEnumerator BuffPartyRoutine(float attackPct, float defPct, float duration)
    {
        // Buff Player
        if (PlayerSetup.instance != null)
        {
            Stats s = PlayerSetup.instance.stats;
            if (s != null)
            {
                PlayerSetup.instance.StartCoroutine(BuffRoutine(s, attackPct, defPct, duration));
            }
        }

        // Buff Allies
        AllySetup[] allies = Object.FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        foreach (AllySetup ally in allies)
        {
            Stats s = ally.stats;
            if (s != null)
            {
                ally.StartCoroutine(BuffRoutine(s, attackPct, defPct, duration));
            }
        }
        
        yield return null;
    }
}
