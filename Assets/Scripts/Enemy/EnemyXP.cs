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

        float xp = level * 10;
        if (isBoss) xp *= 5;

        return xp;
    }
}