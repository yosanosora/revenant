using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AllyInfo : MonoBehaviour
{
    [Header("Target Ally")]
    [Tooltip("Nama karakter Ally sesuai dengan CharacterData")]
    public string targetAllyName;

    [Header("UI Elements")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;
    public Image hpFill;
    public Image manaFill;
    public Image xpFill;
    public GameObject uiPanel;

    private AllySetup targetAlly;
    private HealthSystem healthSystem;
    private ManaSystem manaSystem;
    private PlayerLevel levelSystem;
    private AllyAI allyAI;

    private int lastHP = -1;
    private int lastMaxHP = -1;
    private int lastMana = -1;
    private int lastMaxMana = -1;
    private int lastXP = -1;
    private int lastMaxXP = -1;
    private int lastLevel = -1;

    private float findAllyTimer = 0f;

    void Start()
    {
        if (hpFill != null) hpFill.type = Image.Type.Filled;
        if (manaFill != null) manaFill.type = Image.Type.Filled;
        if (xpFill != null) xpFill.type = Image.Type.Filled;
        FindAlly();
    }

    void SetPanelVisible(bool isVisible)
    {
        if (uiPanel != null && uiPanel.activeSelf != isVisible)
        {
            uiPanel.SetActive(isVisible);
        }
    }

    void Update()
    {
        if (targetAlly == null)
        {
            findAllyTimer -= Time.deltaTime;
            if (findAllyTimer <= 0f)
            {
                findAllyTimer = 1f;
                FindAlly();
            }
        }

        if (targetAlly != null && targetAlly.gameObject.activeInHierarchy)
        {
            bool isJoined = true;
            if (allyAI != null)
            {
                isJoined = allyAI.isCompanionActive;
            }

            if (isJoined)
            {
                SetPanelVisible(true);

                if (nameText != null && targetAlly.stats != null) 
                    nameText.text = targetAlly.stats.name;

                if (levelText != null && levelSystem != null && targetAlly.stats != null)
                {
                    if (lastLevel != targetAlly.stats.level)
                    {
                        levelText.text = "Lv " + targetAlly.stats.level;
                        lastLevel = targetAlly.stats.level;
                    }
                }
                
                if (healthSystem != null)
                {
                    int currentHP = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP));
                    int maxHP = Mathf.RoundToInt(healthSystem.GetMaxHP());
                    
                    if (currentHP != lastHP || maxHP != lastMaxHP)
                    {
                        if (hpText != null) hpText.text = currentHP + " / " + maxHP;
                        if (hpFill != null) hpFill.fillAmount = Mathf.Clamp01((float)currentHP / maxHP);
                        lastHP = currentHP;
                        lastMaxHP = maxHP;
                    }
                }

                if (manaSystem != null)
                {
                    int currentMana = Mathf.RoundToInt(manaSystem.currentMana);
                    int maxMana = Mathf.RoundToInt(manaSystem.GetMaxMana());

                    if (currentMana != lastMana || maxMana != lastMaxMana)
                    {
                        if (manaText != null) manaText.text = currentMana + " / " + maxMana;
                        if (manaFill != null) manaFill.fillAmount = Mathf.Clamp01((float)currentMana / maxMana);
                        lastMana = currentMana;
                        lastMaxMana = maxMana;
                    }
                }
                
                if (levelSystem != null)
                {
                    int currentXP = Mathf.RoundToInt(levelSystem.currentXP);
                    int requiredXP = Mathf.RoundToInt(levelSystem.GetXPRequired());

                    if (currentXP != lastXP || requiredXP != lastMaxXP)
                    {
                        if (xpFill != null) xpFill.fillAmount = Mathf.Clamp01((float)currentXP / requiredXP);
                        lastXP = currentXP;
                        lastMaxXP = requiredXP;
                    }
                }
            }
            else
            {
                SetPanelVisible(false);
            }
        }
        else
        {
            SetPanelVisible(false);
        }
    }

    void FindAlly()
    {
        AllySetup[] allAllies = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        AllySetup foundInactive = null;

        foreach (AllySetup ally in allAllies)
        {
            if (ally.stats != null && ally.stats.name == targetAllyName)
            {
                AllyAI ai = ally.GetComponent<AllyAI>();
                if (ai != null && ai.isCompanionActive)
                {
                    targetAlly = ally;
                    healthSystem = ally.GetComponent<HealthSystem>();
                    manaSystem = ally.GetComponent<ManaSystem>();
                    levelSystem = ally.GetComponent<PlayerLevel>();
                    allyAI = ai;
                    return;
                }
                else if (foundInactive == null)
                {
                    foundInactive = ally;
                }
            }
        }

        if (foundInactive != null)
        {
            targetAlly = foundInactive;
            healthSystem = foundInactive.GetComponent<HealthSystem>();
            manaSystem = foundInactive.GetComponent<ManaSystem>();
            levelSystem = foundInactive.GetComponent<PlayerLevel>();
            allyAI = foundInactive.GetComponent<AllyAI>();
        }
    }
}
