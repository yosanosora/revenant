using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public string itemName;
    public Sprite icon;
    [TextArea]
    public string description;

    [Header("Item")]
    public ItemType itemType;
    public bool stackable = true;
    public int maxStack = 99;

    [Header("Effects")]
    public int healHP;
    public int healMP;

    [Header("Price")]
    public int buyPrice;
    public int sellPrice;
}