# Inventory System Documentation

Sistem inventory pada game **Revenant** dirancang untuk mengelola penyimpanan item pemain, penggunaan item, serta manajemen gold dengan arsitektur modular menggunakan Unity.

---

## 1. Arsitektur Utama

Sistem ini terdiri dari tiga komponen utama:
*   **InventoryManager (Singleton)**: Pusat kendali data inventory dan gold selama runtime. Diakses secara global melalui `InventoryManager.Instance`.
*   **ItemData (ScriptableObject)**: Template cetak biru (blueprint) data item statis (nama, deskripsi, ikon, harga beli/jual, efek HP/MP). Dapat dibuat langsung dari Unity Editor (`Create -> Game -> Item`).
*   **InventoryItem (Serializable Class)**: Menyimpan representasi instansiasi item yang sedang disimpan beserta jumlahnya (`quantity`).

---

## 2. API / Fungsi Penting di `InventoryManager.cs`

### `AddItem(ItemData item, int amount)`
Menambahkan item ke dalam list inventory pemain.
*   **Parameter**: 
    *   `ItemData item`: Objek data item yang ingin ditambahkan.
    *   `int amount`: Jumlah item yang ingin ditambahkan (default = `1`).
*   **Kembalian (`bool`)**: Mengembalikan `true` jika item berhasil ditambahkan ke slot, dan `false` jika inventory penuh (`maxSlots`).
*   **Logika Stackable**:
    *   Jika item **tidak bisa di-stack** (`item.stackable = false`), setiap unit item akan menempati slot barunya sendiri sampai slot penuh.
    *   Jika item **bisa di-stack** (`item.stackable = true`), script akan mencari slot item sejenis yang belum penuh (`< item.maxStack`) lalu mengisinya. Jika semua slot sejenis penuh atau belum ada slot item tersebut, slot baru akan dibuat.

### `RemoveItem(InventoryItem inventoryItem, int amount)`
Mengurangi jumlah item dari slot tertentu.
*   **Parameter**:
    *   `InventoryItem inventoryItem`: Slot item di inventory yang ingin dikurangi.
    *   `int amount`: Jumlah pengurangan (default = `1`).
*   **Logika**: Mengurangi nilai `quantity` dari item tersebut. Jika `quantity` bernilai `0` atau kurang, slot item akan dihapus dari daftar list inventory (`items.Remove`).

### `HasItem(InventoryItem inventoryItem)`
Mengecek keberadaan suatu slot item di dalam inventory.
*   **Kembalian (`bool`)**: Mengembalikan `true` jika slot item valid, terdaftar di list inventory, dan jumlahnya lebih besar dari 0.

### `UseItem(InventoryItem inventoryItem)`
Menggunakan item konsumsi (seperti potion untuk menyembuhkan HP/MP) dari inventory.
*   **Logika**:
    *   Mengecek apakah item tersedia menggunakan `HasItem()`.
    *   *(Placeholder untuk dihubungkan ke Character/Stats System)*: Membaca nilai `healHP` dan `healMP` dari item untuk menyembuhkan status player.
    *   Mengurangi jumlah item sebanyak 1 unit melalui `RemoveItem()`.

---

## 3. Manajemen Gold (Keuangan Pemain)

Gold disimpan dalam tipe data `int` dengan batas minimum `0` (tidak bisa minus).

### `AddGold(int amount)`
Menambahkan gold pemain dan memicu event pembaruan UI.
*   **Parameter**: `int amount` (Jumlah gold yang ditambahkan).
*   **Event**: Memanggil event C# `OnGoldChanged` untuk memperbarui teks UI secara otomatis.

### `SpendGold(int amount)`
Mengurangi gold pemain secara aman (untuk transaksi seperti beli item).
*   **Parameter**: `int amount` (Jumlah gold yang ingin digunakan).
*   **Kembalian (`bool`)**: 
    *   Mengembalikan `false` jika saldo gold pemain tidak mencukupi (mencegah gold minus).
    *   Mengembalikan `true` jika transaksi berhasil (gold berhasil dipotong) dan memicu event `OnGoldChanged`.

---

## 4. Cara Penggunaan untuk Programmer Lain

### Menambah Item Lewat Script
```csharp
// Contoh menambahkan 5 buah HP Potion ke inventory player
public ItemData potionItemData;

void GrantLoot()
{
    bool success = InventoryManager.Instance.AddItem(potionItemData, 5);
    if (success)
    {
        Debug.Log("Item berhasil ditambahkan!");
    }
    else
    {
        Debug.Log("Inventory penuh, item dibuang ke tanah!");
    }
}
```

### Transaksi Belanja
```csharp
public ItemData itemToBuy;

void TryBuyItem()
{
    int price = itemToBuy.buyPrice;
    
    // Cek apakah uang cukup dan potong uangnya
    if (InventoryManager.Instance.SpendGold(price))
    {
        // Tambahkan item ke inventory
        InventoryManager.Instance.AddItem(itemToBuy, 1);
        Debug.Log("Pembelian berhasil!");
    }
    else
    {
        Debug.Log("Uang tidak cukup!");
    }
}
```
