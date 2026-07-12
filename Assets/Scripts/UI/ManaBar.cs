using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour
{
    public Slider slider;

    public ManaSystem playerMana;

    void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (playerMana == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerMana = player.GetComponent<ManaSystem>();
            }
        }
    }

    void Update()
    {
        if (slider != null && playerMana != null)
        {
            slider.minValue = 0;
            slider.maxValue = playerMana.GetMaxMana();
            slider.value = playerMana.currentMana;
        }
    }
}
