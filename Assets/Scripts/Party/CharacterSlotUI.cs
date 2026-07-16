using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class CharacterSlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Elements")]
    public Image portraitImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;
    public Image hpFill;
    public Image manaFill;
    public Image xpFill;

    private CharacterData characterData;
    private GameObject targetObject;
    private HealthSystem healthSystem;
    private ManaSystem manaSystem;
    private PlayerLevel levelSystem;

    private float findTimer = 0f;
    private Image backgroundImage;
    private Color originalColor;

    private void Awake()
    {
        backgroundImage = GetComponent<Image>();
        if (backgroundImage != null)
        {
            originalColor = backgroundImage.color;
        }
    }

    public void Setup(CharacterData data)
    {
        characterData = data;

        if (characterData != null)
        {
            if (nameText != null) nameText.text = characterData.characterName;
            if (portraitImage != null) portraitImage.sprite = characterData.portrait;
        }

        // Reset references agar mencari ulang objek yang sesuai di scene baru
        targetObject = null;
        healthSystem = null;
        manaSystem = null;
        levelSystem = null;
        
        FindCharacterObject();
        
        // Update nilai UI secara instan demi mencegah kedipan/flicker visual data bawaan editor
        UpdateUIValues();
    }

    private void Start()
    {
        if (hpFill != null) hpFill.type = Image.Type.Filled;
        if (manaFill != null) manaFill.type = Image.Type.Filled;
        if (xpFill != null) xpFill.type = Image.Type.Filled;
    }

    private void Update()
    {
        if (characterData == null) return;

        // Jika objek karakter di scene belum ditemukan, cari berkala
        if (targetObject == null)
        {
            findTimer -= Time.deltaTime;
            if (findTimer <= 0f)
            {
                findTimer = 1f;
                FindCharacterObject();
            }
        }

        // Update nilai UI secara real-time dari komponen di scene
        UpdateUIValues();
    }

    private void UpdateUIValues()
    {
        if (characterData == null) return;

        if (targetObject != null && targetObject.activeInHierarchy)
        {
            // Level
            if (levelSystem != null && levelText != null)
            {
                levelText.text = "Lv " + levelSystem.stats.level;
            }

            // HP
            if (healthSystem != null)
            {
                int currentHP = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP));
                int maxHP = Mathf.RoundToInt(healthSystem.GetMaxHP());
                if (hpText != null) hpText.text = currentHP + " / " + maxHP;
                if (hpFill != null) hpFill.fillAmount = Mathf.Clamp01((float)currentHP / maxHP);
            }

            // Mana
            if (manaSystem != null)
            {
                int currentMana = Mathf.RoundToInt(manaSystem.currentMana);
                int maxMana = Mathf.RoundToInt(manaSystem.GetMaxMana());
                if (manaText != null) manaText.text = currentMana + " / " + maxMana;
                if (manaFill != null) manaFill.fillAmount = Mathf.Clamp01((float)currentMana / maxMana);
            }

            // XP
            if (levelSystem != null && xpFill != null)
            {
                float currentXP = levelSystem.currentXP;
                float requiredXP = levelSystem.GetXPRequired();
                xpFill.fillAmount = Mathf.Clamp01(currentXP / requiredXP);
            }
        }
    }

    private void FindCharacterObject()
    {
        if (string.IsNullOrEmpty(characterData.joinFlag))
        {
            // Karakter utama (Player)
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                targetObject = player;
                healthSystem = player.GetComponent<HealthSystem>();
                manaSystem = player.GetComponent<ManaSystem>();
                levelSystem = player.GetComponent<PlayerLevel>();
            }
        }
        else
        {
            // AI Companion (Ally)
            AllySetup[] allAllies = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
            foreach (var ally in allAllies)
            {
                if (ally.data != null && ally.data.characterName == characterData.characterName)
                {
                    targetObject = ally.gameObject;
                    healthSystem = ally.GetComponent<HealthSystem>();
                    manaSystem = ally.GetComponent<ManaSystem>();
                    levelSystem = ally.GetComponent<PlayerLevel>();
                    break;
                }
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (InventoryUI.Instance != null && InventoryUI.Instance.IsTargetingMode)
        {
            if (healthSystem != null)
            {
                InventoryUI.Instance.ApplyItemToTarget(healthSystem);
                
                // Kembalikan warna asli
                if (backgroundImage != null)
                {
                    backgroundImage.color = originalColor;
                }
            }
            else
            {
                Debug.LogWarning($"[CharacterSlotUI] Tidak dapat menggunakan item karena healthSystem {characterData?.characterName} null!");
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (InventoryUI.Instance != null && InventoryUI.Instance.IsTargetingMode)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = new Color(0.4f, 1f, 0.4f, 0.5f); // Hijau transparan premium
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (backgroundImage != null)
        {
            backgroundImage.color = originalColor;
        }
    }
}
