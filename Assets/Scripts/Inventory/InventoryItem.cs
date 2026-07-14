using System;

[Serializable]
public class InventoryItem
{
    public ItemData item;
    public int quantity;

    public InventoryItem(ItemData item, int amount)
    {
        this.item = item;
        quantity = amount;
    }
}