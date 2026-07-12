using UnityEngine;

public class EnemyXP : MonoBehaviour
{
    private EnemySetup setup;

    void Awake()
    {
        setup = GetComponent<EnemySetup>();
    }

    public void DistributeXP()
    {
        int level = setup.GetLevel();
        bool isBoss = setup.IsBoss();
        bool isTutorial = setup.IsTutorial();

        float xp = level * 10;
        if (isBoss) xp *= 5;
        if (isTutorial) xp = 0;

        if (xp <= 0) return;

        // Berikan XP ke semua anggota party (Player + Ally) yang aktif
        PlayerLevel[] partyMembers = FindObjectsByType<PlayerLevel>(FindObjectsSortMode.None);
        foreach (PlayerLevel member in partyMembers)
        {
            if (member.gameObject.activeInHierarchy)
            {
                member.GainXP(xp);
            }
        }
    }
}