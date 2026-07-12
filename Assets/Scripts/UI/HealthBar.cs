using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public HealthSystem playerHealth;

    void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<HealthSystem>();
            }
        }
    }

    void Update()
    {
        if (playerHealth != null && slider != null)
        {
            slider.minValue = 0;
            slider.maxValue = playerHealth.GetMaxHP();
            slider.value = playerHealth.currentHP;
        }
    }
}
