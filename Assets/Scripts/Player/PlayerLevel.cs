using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    private Stats stats;
    private float currentXP = 0;

    public void Init(Stats s)
    {
        stats = s;
    }

    float GetXPRequired()
    {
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
        stats.level++;
        Debug.Log("Level Up! Lv " + stats.level);
    }
}