using System.Collections.Generic;
using UnityEngine;

public class Merchant : MonoBehaviour
{
    [Header("Merchant Settings")]
    public string merchantName = "Pedagang";
    public List<ItemData> itemsForSale = new List<ItemData>();
    
    [Header("Interaction Settings")]
    [Tooltip("Jarak maksimal pemain untuk bisa berinteraksi.")]
    public float interactionRadius = 2.5f;

    [Tooltip("Ikon petunjuk interaksi (misal ikon tombol E) yang otomatis muncul saat dekat.")]
    public GameObject interactionPromptIcon;

    private bool isPlayerNear = false;
    private bool wasPlayerNear = false;
    private Transform player;

    private void Start()
    {
        // Cari player di scene saat game dimulai
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        if (interactionPromptIcon != null)
        {
            interactionPromptIcon.SetActive(false);
        }
    }

    private void Update()
    {
        // Re-resolve player reference if it was destroyed (due to DontDestroyOnLoad duplication)
        if (player == null)
        {
            if (PlayerSetup.instance != null)
            {
                player = PlayerSetup.instance.transform;
            }
            else
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
            }
        }

        if (player == null) return;

        // Batasi interaksi jika game sedang dipause, player mati (Game Over), atau dalam cutscene
        if (Time.timeScale == 0f) return;

        // Cek jarak antara player dan NPC merchant
        float distance = Vector2.Distance(transform.position, player.position);
        isPlayerNear = (distance <= interactionRadius);

        // Tampilkan/sembunyikan ikon petunjuk interaksi
        if (interactionPromptIcon != null)
        {
            interactionPromptIcon.SetActive(isPlayerNear);
        }

        // Jika pemain menjauh, otomatis tutup menu toko
        if (wasPlayerNear && !isPlayerNear)
        {
            Debug.Log($"[Merchant] Pemain menjauh dari {merchantName}. Menutup toko.");
            if (MerchantShopUI.Instance != null)
            {
                MerchantShopUI.Instance.CloseShop();
            }
        }
        wasPlayerNear = isPlayerNear;

        // Buka toko saat menekan E di dekat merchant
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"[Merchant] Menekan E! isPlayerNear: {isPlayerNear}, MerchantShopUI.Instance: {(MerchantShopUI.Instance != null ? "Ada" : "NULL")}");
            OpenShop();
        }
    }

    // Fungsi Publik untuk dipanggil oleh UnityEvent (seperti On Interact di NpcController)
    public void OpenShop()
    {
        Debug.Log($"[Merchant] Memanggil OpenShop(). MerchantShopUI.Instance: {(MerchantShopUI.Instance != null ? "Ada" : "NULL")}");
        if (MerchantShopUI.Instance != null)
        {
            MerchantShopUI.Instance.OpenShop(this);
        }
        else
        {
            Debug.LogError("[Merchant] Gagal membuka toko: MerchantShopUI.Instance tidak ditemukan di scene!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Gambar lingkaran jangkauan interaksi di scene editor untuk mempermudah visualisasi
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
