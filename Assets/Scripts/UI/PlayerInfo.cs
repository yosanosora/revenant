using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerInfo : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;

    public PlayerSetup player;
    private HealthSystem healthSystem;
    private ManaSystem manaSystem;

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
                }
            }
        }

        if (player != null && player.stats != null && player.data != null)
        {
            if (healthSystem == null) healthSystem = player.GetComponent<HealthSystem>();
            if (manaSystem == null) manaSystem = player.GetComponent<ManaSystem>();

            if (nameText != null) nameText.text = player.data.characterName;
            if (levelText != null) levelText.text = "Lv " + player.stats.level;
            
            if (hpText != null && healthSystem != null)
                hpText.text = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP)) + "/" + Mathf.RoundToInt(healthSystem.GetMaxHP());
            
            if (manaText != null && manaSystem != null)
                manaText.text = Mathf.RoundToInt(manaSystem.currentMana) + "/" + Mathf.RoundToInt(manaSystem.GetMaxMana());
        }
    }
}