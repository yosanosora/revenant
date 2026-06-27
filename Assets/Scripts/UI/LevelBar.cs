using UnityEngine;
using UnityEngine.UI;

public class LevelBar : MonoBehaviour
{
    public Slider slider;
    public PlayerLevel playerLevel;

    void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (playerLevel == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerLevel = player.GetComponent<PlayerLevel>();
            }
        }
    }

    void Update()
    {
        if (playerLevel != null && slider != null)
        {
            slider.minValue = 0;
            slider.maxValue = playerLevel.GetXPRequired();
            slider.value = playerLevel.currentXP;
        }
    }
}
