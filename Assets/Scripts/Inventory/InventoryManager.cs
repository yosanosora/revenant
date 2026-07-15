using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public static event Action OnGoldChanged;

    [Header("Inventory")]
    public int maxSlots = 32;
    public List<InventoryItem> items = new();

    [Header("Gold")]
    public int gold = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null)
            return false;

        // Item tidak bisa di-stack
        if (!item.stackable)
        {
            for (int i = 0; i < amount; i++)
            {
                if (items.Count >= maxSlots)
                {
                    Debug.Log("Inventory penuh!");
                    return false;
                }

                items.Add(new InventoryItem(item, 1));
            }

            return true;
        }

        int remaining = amount;

        // Isi stack yang belum penuh
        foreach (InventoryItem inv in items)
        {
            if (inv.item != item)
                continue;

            if (inv.quantity >= item.maxStack)
                continue;

            int freeSpace = item.maxStack - inv.quantity;
            int addAmount = Mathf.Min(freeSpace, remaining);

            inv.quantity += addAmount;
            remaining -= addAmount;

            if (remaining <= 0)
                return true;
        }

        // Buat stack baru
        while (remaining > 0)
        {
            if (items.Count >= maxSlots)
            {
                Debug.Log("Inventory penuh!");
                return false;
            }

            int addAmount = Mathf.Min(item.maxStack, remaining);

            items.Add(new InventoryItem(item, addAmount));

            remaining -= addAmount;
        }

        return true;
    }

    public void RemoveItem(InventoryItem inventoryItem, int amount = 1)
    {
        if (inventoryItem == null)
            return;

        inventoryItem.quantity -= amount;

        if (inventoryItem.quantity <= 0)
            items.Remove(inventoryItem);
    }

    public bool HasItem(InventoryItem inventoryItem)
    {
        return inventoryItem != null &&
            items.Contains(inventoryItem) &&
            inventoryItem.quantity > 0;
    }

    public void UseItem(InventoryItem inventoryItem, HealthSystem targetCharacter)
    {
        if (!HasItem(inventoryItem))
            return;

        if (targetCharacter == null)
        {
            Debug.LogWarning("No target selected to use item on!");
            return;
        }

        bool itemUsed = false;

        // Apply HP healing
        if (inventoryItem.item.healHP > 0)
        {
            // Calculate heal amount based on potion logic if needed, or flat amount
            targetCharacter.Heal(inventoryItem.item.healHP);
            itemUsed = true;
        }

        // Apply MP healing (If you have a mana system, put it here)
        // if (inventoryItem.item.healMP > 0 && targetCharacter.TryGetComponent(out ManaSystem mpSystem))
        // {
        //     mpSystem.RestoreMP(inventoryItem.item.healMP);
        //     itemUsed = true;
        // }
        // For now, assume item is used if it heals HP or we just consume it.
        
        if (itemUsed || inventoryItem.item.itemType == ItemType.Consumable)
        {
            RemoveItem(inventoryItem);
            Debug.Log($"Used {inventoryItem.item.itemName} on {targetCharacter.gameObject.name}");
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;

        OnGoldChanged?.Invoke();
    }

    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;

        OnGoldChanged?.Invoke();

        return true;
    }

    public List<InventoryItem> GetInventoryItems()
    {
        return new List<InventoryItem>(items);
    }

    public void LoadInventory(List<SavedItem> savedItems, int savedGold)
    {
        items.Clear();
        gold = savedGold;

        if (savedItems != null)
        {
            foreach (var savedItem in savedItems)
            {
                ItemData loadedItem = Resources.Load<ItemData>("Items/" + savedItem.itemName);
                if (loadedItem != null)
                {
                    items.Add(new InventoryItem(loadedItem, savedItem.quantity));
                }
                else
                {
                    Debug.LogWarning($"[InventoryManager] Could not load item data for: {savedItem.itemName}");
                }
            }
        }

        OnGoldChanged?.Invoke();
    }
}