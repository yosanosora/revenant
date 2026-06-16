using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Game/Character")]
public class CharacterData : ScriptableObject
{
    public float baseHP;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;
}