using UnityEngine;

public class EnemyXP : MonoBehaviour
{
    private EnemySetup setup;

    void Awake()
    {
        setup = GetComponent<EnemySetup>();
    }

    public float GetXP()
    {
        int level = setup.GetLevel();
        bool isBoss = setup.IsBoss();
        bool isTutorial = setup.IsTutorial();

        float xp = level * 10;
        if (isBoss) xp *= 5;
        if (isTutorial) xp = 0;

        return xp;
    }
}