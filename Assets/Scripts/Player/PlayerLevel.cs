using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public Stats stats { get; private set; }
    public float currentXP { get; private set; } = 0;

    [Header("VFX")]
    public Transform vfxSpawnPoint;

    public void Init(Stats s)
    {
        stats = s;
    }

    public float GetXPRequired()
    {
        if (stats == null) return 999999f;
        return 50f * Mathf.Pow(stats.level, 1.5f);
    }

    public void GainXP(float amount)
    {
        currentXP += amount;

        while (currentXP >= GetXPRequired())
        {
            currentXP -= GetXPRequired();
            LevelUp();
        }
    }

    void LevelUp()
    {
        CharacterSFX sfx = GetComponent<CharacterSFX>();
        if (sfx != null)
        {
            sfx.PlayLevelUp();
        }

        if (VFXManager.instance != null)
        {
            Transform spawnTarget = (vfxSpawnPoint != null) ? vfxSpawnPoint : transform;
            VFXManager.instance.PlayLevelUpVFX(spawnTarget);
        }

        stats.level++;
        Debug.Log("Level Up! Lv " + stats.level);

        HealthSystem health = GetComponent<HealthSystem>();
        if (health != null)
        {
            if (health.currentHP <= 0) 
            {
                health.Revive(1f);
            }
            else 
            {
                health.currentHP = health.GetMaxHP();
            }
        }

        ManaSystem mana = GetComponent<ManaSystem>();
        if (mana != null)
        {
            mana.RestoreManaPercentage(1f);
        }
    }
}