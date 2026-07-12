using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Game/Character")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public float baseHP;
    public float baseMana;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;
}