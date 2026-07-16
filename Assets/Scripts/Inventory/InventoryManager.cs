using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public static event Action OnGoldChanged;
    public static event Action OnInventoryChanged;

    [Header("Inventory")]
    public int maxSlots = 32;
    public List<InventoryItem> items = new();

    [Header("Gold")]
    public int gold = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null)
            return false;

        bool changed = false;

        // Item tidak bisa di-stack
        if (!item.stackable)
        {
            for (int i = 0; i < amount; i++)
            {
                if (items.Count >= maxSlots)
                {
                    Debug.Log("Inventory penuh!");
                    if (changed)
                        OnInventoryChanged?.Invoke();
                    return false;
                }

                items.Add(new InventoryItem(item, 1));
                changed = true;
            }

            if (changed)
                OnInventoryChanged?.Invoke();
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
            changed = true;

            if (remaining <= 0)
            {
                if (changed)
                    OnInventoryChanged?.Invoke();
                return true;
            }
        }

        // Buat stack baru
        while (remaining > 0)
        {
            if (items.Count >= maxSlots)
            {
                Debug.Log("Inventory penuh!");
                if (changed)
                    OnInventoryChanged?.Invoke();
                return false;
            }

            int addAmount = Mathf.Min(item.maxStack, remaining);

            items.Add(new InventoryItem(item, addAmount));
            changed = true;

            remaining -= addAmount;
        }

        if (changed)
            OnInventoryChanged?.Invoke();
        return true;
    }

    public void RemoveItem(InventoryItem inventoryItem, int amount = 1)
    {
        if (inventoryItem == null)
            return;

        inventoryItem.quantity -= amount;

        if (inventoryItem.quantity <= 0)
            items.Remove(inventoryItem);

        OnInventoryChanged?.Invoke();
    }

    public bool HasItem(InventoryItem inventoryItem)
    {
        return inventoryItem != null &&
            items.Contains(inventoryItem) &&
            inventoryItem.quantity > 0;
    }

    public void UseItem(InventoryItem inventoryItem, HealthSystem targetCharacter)
    {
        Debug.Log($"[InventoryManager] UseItem dipanggil untuk {inventoryItem.item.itemName} ke target {targetCharacter.gameObject.name}");
        if (!HasItem(inventoryItem))
        {
            Debug.LogWarning($"[InventoryManager] Item tidak ditemukan di inventory list!");
            return;
        }

        if (targetCharacter == null)
        {
            Debug.LogWarning("[InventoryManager] Karakter target bernilai null!");
            return;
        }

        bool itemUsed = false;

        // Apply HP healing
        if (inventoryItem.item.healHP > 0)
        {
            targetCharacter.Heal(inventoryItem.item.healHP);
            itemUsed = true;
            if (SFXManager.instance != null) SFXManager.instance.PlaySFX("restore_hp");
        }

        // Apply MP healing
        if (inventoryItem.item.healMP > 0 && targetCharacter.TryGetComponent(out ManaSystem mpSystem))
        {
            mpSystem.RestoreMana(inventoryItem.item.healMP);
            itemUsed = true;
            if (SFXManager.instance != null) SFXManager.instance.PlaySFX("restore_mana");
        }
        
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