using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SkillUseSlotUI : MonoBehaviour, IPointerClickHandler
{
    // Event static untuk didengarkan oleh script lain (misalnya script movement karakter atau animasi)
    public static event System.Action<SkillData> OnSkillUsed;

    [Header("UI References")]
    public Image portrait;
    public Image cooldownImage;
    public TMP_Text keyText;

    private SkillData skillData;
    private int skillIndex = -1;
    private float remainingCooldown = 0f;

    public void Setup(SkillData skill, int index)
    {
        skillData = skill;
        skillIndex = index;
        remainingCooldown = 0f;

        if (portrait != null)
        {
            portrait.sprite = skill.icon;
        }

        if (cooldownImage != null)
        {
            cooldownImage.fillAmount = 0f;
        }

        if (keyText != null)
        {
            keyText.text = index >= 0 && index < 6 ? (index + 1).ToString() : "";
        }
    }

    private void Update()
    {
        // 1. Hitung mundur cooldown
        if (remainingCooldown > 0f)
        {
            remainingCooldown -= Time.deltaTime;
            remainingCooldown = Mathf.Max(remainingCooldown, 0f);
            
            if (cooldownImage != null)
            {
                cooldownImage.fillAmount = remainingCooldown / skillData.cooldown;
            }
        }
        else
        {
            if (cooldownImage != null)
            {
                cooldownImage.fillAmount = 0f;
            }
        }

        // 2. Deteksi hotkey (baik angka biasa maupun Numpad / Keypad)
        if (IsHotkeyTriggered())
        {
            TryUseSkill();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            TryUseSkill();
        }
    }

    public void TryUseSkill()
    {
        if (skillData == null) return;
        if (remainingCooldown > 0f) return;

        if (PlayerSetup.instance == null) return;
        ManaSystem playerMana = PlayerSetup.instance.GetComponent<ManaSystem>();
        if (playerMana == null) return;

        if (playerMana.currentMana < skillData.manaCost)
        {
            Debug.LogWarning($"[SkillUseSlotUI] Mana tidak cukup untuk menggunakan {skillData.skillName}!");
            return;
        }

        if (playerMana.ConsumeMana(skillData.manaCost))
        {
            remainingCooldown = skillData.cooldown;
            
            if (SFXManager.instance != null)
            {
                SFXManager.instance.PlaySFX("use_skill");
            }

            Debug.Log($"[SkillUseSlotUI] Menggunakan skill {skillData.skillName}! Mengurangi {skillData.manaCost} MP.");

            // Pemicu event statik untuk dideteksi script/animator karakter
            OnSkillUsed?.Invoke(skillData);
        }
    }

    private bool IsHotkeyTriggered()
    {
        if (skillIndex < 0 || skillIndex > 5) return false;

        switch (skillIndex)
        {
            case 0: return Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1);
            case 1: return Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2);
            case 2: return Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3);
            case 3: return Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4);
            case 4: return Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5);
            case 5: return Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6);
            default: return false;
        }
    }
}
