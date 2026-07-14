using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerInfo : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;
    public Image hpFill;
    public Image manaFill;
    public Image xpFill;

    public PlayerSetup player;
    private HealthSystem healthSystem;
    private ManaSystem manaSystem;
    private PlayerLevel levelSystem;

    void Update()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.GetComponent<PlayerSetup>();
                if (player != null)
                {
                    healthSystem = player.GetComponent<HealthSystem>();
                    manaSystem = player.GetComponent<ManaSystem>();
                    levelSystem = player.GetComponent<PlayerLevel>();
                }
            }
        }

        if (player != null && player.stats != null && player.data != null)
        {
            if (healthSystem == null) healthSystem = player.GetComponent<HealthSystem>();
            if (manaSystem == null) manaSystem = player.GetComponent<ManaSystem>();
            if (levelSystem == null) levelSystem = player.GetComponent<PlayerLevel>();

            if (nameText != null) nameText.text = player.data.characterName;
            if (levelText != null) levelText.text = "Lv " + player.stats.level;
            
            // if (hpText != null && healthSystem != null)
            //     hpText.text = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP)).ToString();

            // if (hpText != null && healthSystem != null)
            //     hpText.text = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP)) + "/" + Mathf.RoundToInt(healthSystem.GetMaxHP());           
            
            if (hpFill != null && healthSystem != null)
                hpFill.fillAmount = Mathf.Clamp01(healthSystem.currentHP / healthSystem.GetMaxHP());
            
            // if (manaText != null && manaSystem != null)
            //     manaText.text = Mathf.RoundToInt(manaSystem.currentMana).ToString();

            // if (manaText != null && manaSystem != null)
            //     manaText.text = Mathf.RoundToInt(manaSystem.currentMana) + "/" + Mathf.RoundToInt(manaSystem.GetMaxMana());

            if (manaFill != null && manaSystem != null)
                manaFill.fillAmount = Mathf.Clamp01(manaSystem.currentMana / manaSystem.GetMaxMana());

            if (xpFill != null && levelSystem != null)
                xpFill.fillAmount = Mathf.Clamp01(levelSystem.currentXP / levelSystem.GetXPRequired());
        }
    }
}