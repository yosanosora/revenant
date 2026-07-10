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

    public void UseItem(InventoryItem inventoryItem)
    {
        if (!HasItem(inventoryItem))
            return;

        // TODO
        // Nanti connect ke Character System
        // if (inventoryItem.item.healHP > 0)
        //     player.Heal(inventoryItem.item.healHP);

        // if (inventoryItem.item.healMP > 0)
        //     player.RestoreMP(inventoryItem.item.healMP);

        RemoveItem(inventoryItem);

        Debug.Log($"Use {inventoryItem.item.itemName}");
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
}