using System;
using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance;
    public static event Action OnPartyChanged;

    [Header("Character Database")]
    [Tooltip("Daftar semua karakter yang ada di game ini (Lugh, Alden, Eleanor, Klaudia)")]
    public List<CharacterData> allDatabaseCharacters = new List<CharacterData>();

    [Header("Active Party")]
    [Tooltip("Karakter yang saat ini aktif di party. Diisi otomatis.")]
    public List<CharacterData> activeParty = new List<CharacterData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Pengecekan awal saat game dimulai
        CheckPartyUnlocks();
    }

    private void OnEnable()
    {
        FlagManager.OnFlagChanged += HandleFlagChanged;
    }

    private void OnDisable()
    {
        FlagManager.OnFlagChanged -= HandleFlagChanged;
    }

    private void HandleFlagChanged(string flagId)
    {
        CheckPartyUnlocks();
    }

    public void CheckPartyUnlocks()
    {
        if (allDatabaseCharacters == null) return;

        bool partyChanged = false;

        foreach (var charData in allDatabaseCharacters)
        {
            if (charData == null) continue;

            // Karakter utama (tidak butuh flag) otomatis masuk party
            if (string.IsNullOrEmpty(charData.joinFlag))
            {
                if (!activeParty.Contains(charData))
                {
                    activeParty.Add(charData);
                    partyChanged = true;
                }
                continue;
            }

            // AI Companion
            if (FlagManager.instance != null && FlagManager.instance.HasFlag(charData.joinFlag))
            {
                if (!activeParty.Contains(charData))
                {
                    activeParty.Add(charData);
                    partyChanged = true;
                    Debug.Log($"Karakter bergabung ke party: {charData.characterName}");
                }
            }
        }

        if (partyChanged)
        {
            OnPartyChanged?.Invoke();
        }
    }
}
