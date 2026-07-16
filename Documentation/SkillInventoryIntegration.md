# Skill & Inventory Integration Guide

Dokumentasi ini ditujukan agar tim character/dev paham bagaimana `Inventory`, `Skill`, dan `PlayerSetup` saling terhubung di proyek.

---

## 1. Struktur Utama

### PlayerSetup

File: `Assets/Scripts/Player/PlayerSetup.cs`

Fungsi:

- menyiapkan `Stats` untuk karakter
- inisialisasi `HealthSystem`, `Combat`, `PlayerLevel`

Kebutuhan:

- `public CharacterData data;`
- `public Stats stats;`

Contoh:

```csharp
public class PlayerSetup : MonoBehaviour
{
    public CharacterData data;
    public Stats stats;

    void Awake()
    {
        stats = new Stats();
        stats.baseHP = data.baseHP;
        stats.baseAttack = data.baseAttack;
        stats.baseDefense = data.baseDefense;
        stats.baseSpeed = data.baseSpeed;
        stats.level = 1;

        GetComponent<HealthSystem>().Init(stats);
        GetComponent<Combat>().Init(stats);
        GetComponent<PlayerLevel>().Init(stats);
    }
}
```

---

## 2. `Stats` untuk Character

File: `Assets/Scripts/Combat/Stats.cs`

Fungsi:

- menyimpan stat dasar seperti HP, Attack, Defense, Speed
- menyimpan level karakter
- menyimpan daftar skill yang sudah diunlock

Tambahkan / pastikan ada:

```csharp
using System.Collections.Generic;

[System.Serializable]
public class Stats
{
    public float baseHP;
    public float baseAttack;
    public float baseDefense;
    public float baseSpeed;

    public int level = 1;
    public List<SkillData> unlockedSkills = new();

    private float hpGrowth = 10f;
    private float atkGrowth = 2f;
    private float defGrowth = 1.5f;
    private float spdGrowth = 0.5f;

    public float MaxHP => baseHP + (level * hpGrowth);
    public float Attack => baseAttack + (level * atkGrowth);
    public float Defense => baseDefense + (level * defGrowth);
    public float Speed => baseSpeed + (level * spdGrowth);
}
```

Catatan:

- `unlockedSkills` sangat penting untuk tracking skill yang sudah bisa dipakai.
- Pastikan `PlayerSetup` selalu membuat `stats` instance sebelum dipakai.

---

## 3. Skill Data Model

File: `Assets/Scripts/Skill/SkillData.cs`

Fungsi:

- menyimpan data skill dasar
- menyediakan state skill

Contoh schema yang direkomendasikan:

```csharp
using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Game/Skill")]
public class SkillData : ScriptableObject
{
    [Header("Basic Information")]
    public string skillName;
    public Sprite icon;
    public string description;

    [Header("Combat")]
    public int baseDamage;
    public int manaCost;
    public float cooldown;

    [Header("Skill")]
    public SkillType skillType;
    public int requiredLevel;

    public enum SkillState
    {
        Locked,
        Unlocked,
        Equipped
    }

    [HideInInspector]
    public SkillState state;

    [HideInInspector]
    public bool isUnlocked;

    [HideInInspector]
    public bool isEquipped;

    public int GetDamage(int playerLevel)
    {
        return baseDamage * playerLevel;
    }
}
```

Catatan:

- `isUnlocked` dan `isEquipped` dipakai untuk memvisualisasikan state di UI.
- `requiredLevel` digunakan untuk menentukan apakah skill bisa diunlock.

---

## 4. Skill UI

File: `Assets/Scripts/Skill/SkillUi.cs`

Fungsi:

- menampilkan semua slot skill di grid
- refresh ketika skill berubah

Penting:

- `SkillUI.Instance.Refresh()` harus dipanggil setelah skill di-unlock atau di-equip.
- `SkillSlotUi.SetSkill()` membaca `PlayerSetup.stats.level` dan `ps.stats.unlockedSkills`.

Contoh patch flow:

```csharp
public void Refresh()
{
    foreach (Transform child in skillGrid)
        Destroy(child.gameObject);

    slots.Clear();

    foreach (SkillData skill in skillManager.skills)
    {
        SkillSlotUi slot = Instantiate(skillSlotPrefab, skillGrid);
        slot.SetSkill(skill);
        slots.Add(slot);
    }
}
```

---

## 5. Skill Slot UI

File: `Assets/Scripts/Skill/SkillSlotUi.cs`

Fungsi:

- menampilkan icon skill
- menampilkan state icon (`lock`, `unlock`, `equipped`)
- menyesuaikan tampilan berdasarkan level dan unlock state

Kontrol state yang direkomendasikan:

- `LOCKED` → level kurang, icon gelap, `lockIcon`
- `CAN UNLOCK` → level cukup, icon normal, `unlockIcon`
- `UNLOCKED` → skill bisa dipilih, icon normal
- `EQUIPPED` → border hijau, `equippedIcon`

Detail penting di `SetSkill()`:

- cek `PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();`
- bandingkan level dengan `skill.requiredLevel`
- cek `ps.stats.unlockedSkills.Contains(skill)`
- set `skill.isEquipped` untuk equip visual

---

## 6. Unlock Modal UI

File: `Assets/Scripts/Skill/UnlockModalUI.cs`

Fungsi:

- popup context saat klik kanan skill
- menampilkan tombol `Unlock`, `Equip`, atau `Unequip`
- memanggil `UnlockSkill()` ketika tombol ditekan

Logika utama:

- jika skill belum unlocked:
  - jika level cukup → tampil "Unlock"
  - jika level kurang → tampil "Required Lv X"
- jika skill sudah unlocked:
  - jika belum dipakai → tampil "Equip"
  - jika sudah dipakai → tampil "Unequip"

Contoh flow `UnlockSkill()`:

```csharp
public void UnlockSkill()
{
    PlayerSetup ps = FindFirstObjectByType<PlayerSetup>();
    if (ps == null || ps.stats == null || currentSkill == null)
        return;

    if (ps.stats.unlockedSkills == null)
        ps.stats.unlockedSkills = new List<SkillData>();

    bool unlocked = ps.stats.unlockedSkills.Contains(currentSkill) || currentSkill.isUnlocked;

    if (!unlocked)
    {
        if (playerLevel < currentSkill.requiredLevel)
            return;

        ps.stats.unlockedSkills.Add(currentSkill);
        currentSkill.isUnlocked = true;
        currentSkill.state = SkillData.SkillState.Unlocked;
    }
    else
    {
        // equip / unequip logic
    }

    SkillUI.Instance?.Refresh();
    Close();
}
```

Catatan:

- pastikan tombol `unlockButton` sudah di-assign di Inspector
- pastikan `unlockButton.onClick.AddListener(UnlockSkill)` dijalankan di `Awake()`

---

## 7. Inventory System

### InventoryManager

File: `Assets/Scripts/Inventory/InventoryManager.cs`

Fungsi:

- menyimpan daftar item di `items`
- menambah dan menghapus item
- handle gold
- `UseItem()` sebagai entry point item usage

Catatan:

- `UseItem()` saat ini belum connect ke character system. Teman dev karakter harus melanjutkan efek item ke karakter, misalnya heal/restore.

### InventoryUI

File: `Assets/Scripts/Inventory/InventoryUI.cs`

Fungsi:

- menampilkan slot item di grid
- menampilkan detail item
- menampilkan context menu pada klik kanan
- memanggil `InventoryManager.UseItem()` saat item digunakan

Penting:

- `RefreshInventory()` harus dipanggil setelah add/remove item
- `ShowContextMenu()` menempatkan popup di bawah slot item

### ItemSlotUI

File: `Assets/Scripts/Inventory/ItemSlotUI.cs`

Fungsi:

- handle input pointer click / hover
- pilih item ketika klik kiri
- buka context menu ketika klik kanan

---

## 8. Integrasi Character dengan Inventory & Skill

### Karakter perlu menyediakan:

- `PlayerSetup` dengan `stats` yang jelas
- `Stats.level` untuk menentukan eligibility unlock
- `Stats.unlockedSkills` untuk menjaga skill yang sudah dibuka
- mekanisme `PlayerLevel` naik level dan panggil `SkillUI.Instance.Refresh()` jika perlu

### Skill ke Character:

- `UnlockModalUI` menulis skill ke `ps.stats.unlockedSkills`
- `SkillSlotUi` membaca list tersebut dan menyesuaikan tampilan
- `SkillUI.Refresh()` memuat ulang semua slot skill

### Item ke Character:

- `InventoryManager.UseItem()` harus memanggil metode karakter, misalnya:
  - `player.Heal(...)`
  - `player.RestoreMP(...)`
  - `player.GiveBuff(...)`

---

## 9. Checklist untuk Teman Character Dev

1. Pastikan `PlayerSetup` selalu ada di scene dan diassign `CharacterData`.
2. Pastikan `Stats` dibuat di `Awake()` dan tersedia sebelum UI memanggilnya.
3. Pastikan `unlockedSkills` tidak null.
4. Pastikan `SkillUI.Instance`, `InventoryUI.Instance`, dan `InventoryManager.Instance` terinisialisasi.
5. Pastikan Inspector `unlockButton`, `stateIcon`, `lockIcon`, `unlockIcon`, `equippedIcon` terassign.
6. Tambahkan logic efek item di `InventoryManager.UseItem()` jika ingin item mempengaruhi karakter.
7. Tambahkan save/load untuk `stats.level` dan `stats.unlockedSkills` jika perlu persistent progress.

---

## 10. Rekomendasi Peningkatan

- buat `SkillState` dipakai untuk render state di UI dan menyimpan status skill
- jadikan `skill.isEquipped` hanya satu skill aktif jika desain RPG single equip
- buat `InventoryManager.UseItem()` memanggil sistem karakter, jangan hanya `Debug.Log`
- buat save/load `Stats` dan `InventoryItem` agar progress tidak hilang
