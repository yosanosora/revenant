using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float baseHP;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;
}