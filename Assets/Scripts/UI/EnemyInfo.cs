using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyInfo : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI hpText;
    public Image hpFill;

    public EnemySetup enemy;
    private HealthSystem healthSystem;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (enemy == null)
        {
            enemy = GetComponentInParent<EnemySetup>();
            if (enemy != null)
            {
                healthSystem = enemy.GetComponent<HealthSystem>();
            }
        }

        if (enemy != null && enemy.data != null)
        {
            if (healthSystem == null) healthSystem = enemy.GetComponent<HealthSystem>();

            if (infoText != null) infoText.text = enemy.data.enemyName + " Lv " + enemy.GetLevel();
            
            if (healthSystem != null)
            {
                // if (hpText != null)
                //     hpText.text = Mathf.Max(0, Mathf.RoundToInt(healthSystem.currentHP)).ToString();

                if (hpFill != null)
                {
                    hpFill.fillAmount = Mathf.Clamp01(healthSystem.currentHP / healthSystem.GetMaxHP());
                }
            }
        }
    }

    void LateUpdate()
    {
        if (enemy != null)
        {
            float parentSign = Mathf.Sign(enemy.transform.localScale.x);
            transform.localScale = new Vector3(originalScale.x * parentSign, originalScale.y, originalScale.z);
        }
    }
}