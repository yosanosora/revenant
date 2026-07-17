using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SavedItem
{
    public string itemName;
    public int quantity;
}

[System.Serializable]
public class SavedCharacterStats
{
    public Stats stats;
    public float currentHP;
    public float currentMana;
}

[System.Serializable]
public class SaveData
{
    public string sceneName;
    public float spawnX;
    public float spawnY;
    public float spawnZ;

    public float camMinX;
    public float camMaxX;
    public float camMinY;
    public float camMaxY;

    public string bgmName;

    public SavedCharacterStats playerStats;
    public List<SavedCharacterStats> alliesStats = new List<SavedCharacterStats>();

    public List<SavedItem> inventoryItems = new List<SavedItem>();
    public int gold;

    public List<string> flags = new List<string>();
}
