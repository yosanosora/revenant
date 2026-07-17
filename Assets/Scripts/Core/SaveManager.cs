using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string saveFilePath;
    private string lastAutoSaveAreaID = "";
    private string currentSaveAreaID = "";
    private Vector3 currentSavePosition;
    
    public bool isSaveLocked = false;

    public void LockSave() { isSaveLocked = true; }
    public void UnlockSave() { isSaveLocked = false; }

    public bool CanManualSave => !string.IsNullOrEmpty(currentSaveAreaID) && !isSaveLocked;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void EnterSaveArea(string areaID, Vector3 position)
    {
        currentSaveAreaID = areaID;
        currentSavePosition = position;

        // Auto Save logic
        if (lastAutoSaveAreaID != areaID)
        {
            AutoSave();
            lastAutoSaveAreaID = areaID;
        }
    }

    public void ExitSaveArea(string areaID)
    {
        if (currentSaveAreaID == areaID)
        {
            currentSaveAreaID = "";
        }
    }

    public void AutoSave()
    {
        if (isSaveLocked)
        {
            Debug.Log("Auto Save prevented because save is locked (e.g. during cutscene).");
            return;
        }

        Debug.Log($"Auto Saving in Area: {currentSaveAreaID}");
        PerformSave(currentSavePosition);
    }

    public void SaveGameManual()
    {
        if (CanManualSave)
        {
            Debug.Log($"Manual Saving in Area: {currentSaveAreaID}");
            PerformSave(currentSavePosition);
        }
        else
        {
            Debug.LogWarning("Cannot save outside of a Save Area!");
        }
    }

    private void PerformSave(Vector3 position)
    {
        SaveData data = new SaveData();

        data.sceneName = SceneManager.GetActiveScene().name;
        data.spawnX = position.x;
        data.spawnY = position.y;
        data.spawnZ = position.z;

        CameraFollow cam = FindObjectOfType<CameraFollow>();
        if (cam != null)
        {
            data.camMinX = cam.minX;
            data.camMaxX = cam.maxX;
            data.camMinY = cam.minY;
            data.camMaxY = cam.maxY;
        }

        // Player Stats
        if (PlayerSetup.instance != null)
        {
            data.playerStats = new SavedCharacterStats();
            data.playerStats.stats = PlayerSetup.instance.stats;
            
            HealthSystem hpSystem = PlayerSetup.instance.GetComponent<HealthSystem>();
            if (hpSystem != null) data.playerStats.currentHP = hpSystem.currentHP;
            
            ManaSystem mpSystem = PlayerSetup.instance.GetComponent<ManaSystem>();
            if (mpSystem != null) data.playerStats.currentMana = mpSystem.currentMana;
        }

        // Ally Stats
        AllySetup[] allAllies = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        foreach (AllySetup ally in allAllies)
        {
            if (ally.stats != null)
            {
                SavedCharacterStats savedAlly = new SavedCharacterStats();
                savedAlly.stats = ally.stats;
                
                HealthSystem hpSystem = ally.GetComponent<HealthSystem>();
                if (hpSystem != null) savedAlly.currentHP = hpSystem.currentHP;
                
                ManaSystem mpSystem = ally.GetComponent<ManaSystem>();
                if (mpSystem != null) savedAlly.currentMana = mpSystem.currentMana;

                data.alliesStats.Add(savedAlly);
            }
        }

        // Inventory
        if (InventoryManager.Instance != null)
        {
            data.gold = InventoryManager.Instance.gold;
            var items = InventoryManager.Instance.GetInventoryItems();
            foreach (var item in items)
            {
                if (item.item != null)
                {
                    data.inventoryItems.Add(new SavedItem { itemName = item.item.itemName, quantity = item.quantity });
                }
            }
        }

        // Flags
        if (FlagManager.instance != null)
        {
            data.flags = FlagManager.instance.GetFlags();
        }

        // BGM
        if (MusicManager.Instance != null && MusicManager.Instance.currentClip != null)
        {
            data.bgmName = MusicManager.Instance.currentClip.name;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.LogWarning("No save file found!");
            return;
        }

        string json = File.ReadAllText(saveFilePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        Time.timeScale = 1f; // Pastikan waktu berjalan kembali saat memuat game
        StartCoroutine(LoadProcess(data));
    }

    private IEnumerator LoadProcess(SaveData data)
    {
        // Update Flags & Inventory SEBELUM pindah scene
        // Dengan ini, saat scene baru di-load dan script Awake (seperti PlayerSpawner) berjalan, 
        // mereka bisa langsung membaca flag dengan benar.
        if (FlagManager.instance != null)
        {
            FlagManager.instance.SetFlags(data.flags);
        }
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.LoadInventory(data.inventoryItems, data.gold);
        }

        // Load Scene
        yield return SceneManager.LoadSceneAsync(data.sceneName);

        // Tunggu satu frame agar semua script spawner (seperti SceneSpawnPoint) selesai dijalankan.
        // Dengan begitu, posisi player dari Save Data tidak akan tertimpa.
        yield return null;
        yield return new WaitForEndOfFrame();

        Vector3 loadPos = new Vector3(data.spawnX, data.spawnY, data.spawnZ);

        // Update Player
        if (PlayerSetup.instance != null && data.playerStats != null)
        {
            PlayerSetup.instance.transform.position = loadPos;
            PlayerSetup.instance.LoadStats(data.playerStats.stats);
            
            HealthSystem hpSystem = PlayerSetup.instance.GetComponent<HealthSystem>();
            if (hpSystem != null) hpSystem.currentHP = data.playerStats.currentHP;
            
            ManaSystem mpSystem = PlayerSetup.instance.GetComponent<ManaSystem>();
            if (mpSystem != null) mpSystem.SetMana(data.playerStats.currentMana);
        }

        // Update Camera
        CameraFollow cam = FindObjectOfType<CameraFollow>();
        if (cam != null)
        {
            if (data.camMaxX > data.camMinX)
            {
                cam.minX = data.camMinX;
                cam.maxX = data.camMaxX;
                cam.minY = data.camMinY;
                cam.maxY = data.camMaxY;
            }

            // Snap the camera immediately to the player's loaded position to avoid sliding
            cam.transform.position = new Vector3(
                Mathf.Clamp(loadPos.x, cam.minX, cam.maxX),
                Mathf.Clamp(loadPos.y, cam.minY, cam.maxY),
                cam.transform.position.z
            );
        }

        // Update Allies
        AllySetup[] allAlliesLoad = FindObjectsByType<AllySetup>(FindObjectsSortMode.None);
        if (data.alliesStats != null)
        {
            foreach (SavedCharacterStats savedAlly in data.alliesStats)
            {
                foreach (AllySetup allyLoad in allAlliesLoad)
                {
                    if (allyLoad.stats != null && allyLoad.stats.name == savedAlly.stats.name)
                    {
                        allyLoad.transform.position = loadPos;
                        allyLoad.LoadStats(savedAlly.stats);
                        
                        HealthSystem hpSystem = allyLoad.GetComponent<HealthSystem>();
                        if (hpSystem != null) hpSystem.currentHP = savedAlly.currentHP;
                        
                        ManaSystem mpSystem = allyLoad.GetComponent<ManaSystem>();
                        if (mpSystem != null) mpSystem.SetMana(savedAlly.currentMana);
                        
                        break;
                    }
                }
            }
        }

        // Update BGM
        if (!string.IsNullOrEmpty(data.bgmName) && MusicManager.Instance != null)
        {
            AudioClip[] allBGM = Resources.LoadAll<AudioClip>("BGM");
            foreach (var clip in allBGM)
            {
                if (clip.name == data.bgmName)
                {
                    MusicManager.Instance.PlayMusic(clip);
                    break;
                }
            }
        }

        Debug.Log("Game Loaded Successfully!");
    }
}
