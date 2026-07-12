using UnityEngine;
using System.Collections.Generic;

public class FlagCondition : MonoBehaviour
{
    public enum ConditionType { ShowIfHasFlag, HideIfHasFlag }

    [System.Serializable]
    public struct FlagReq
    {
        public string flag;
        public ConditionType condition;
    }

    [Header("Legacy Flag Setup")]
    [Tooltip("Biarkan kosong jika ingin menggunakan Multiple Flags di bawah.")]
    public string targetFlag;
    public ConditionType condition;

    [Header("Multiple Flags Setup")]
    [Tooltip("Tambahkan kondisi flag tambahan di sini. Semua kondisi (termasuk legacy) harus terpenuhi agar objek ini aktif (Logika AND).")]
    public List<FlagReq> additionalFlags = new List<FlagReq>();

    void Awake()
    {
        FlagManager.OnFlagChanged += HandleFlagChanged;
    }

    void OnDestroy()
    {
        FlagManager.OnFlagChanged -= HandleFlagChanged;
    }

    void Start()
    {
        Evaluate();
    }

    void HandleFlagChanged(string flagId)
    {
        if (flagId == targetFlag)
        {
            Evaluate();
            return;
        }

        foreach (var req in additionalFlags)
        {
            if (req.flag == flagId)
            {
                Evaluate();
                return;
            }
        }
    }

    public void Evaluate()
    {
        if (FlagManager.instance == null) return;

        bool shouldBeActive = true;

        // Cek Legacy Flag
        if (!string.IsNullOrEmpty(targetFlag))
        {
            bool hasLegacy = FlagManager.instance.HasFlag(targetFlag);
            if (condition == ConditionType.ShowIfHasFlag) shouldBeActive = hasLegacy;
            if (condition == ConditionType.HideIfHasFlag) shouldBeActive = !hasLegacy;
        }

        // Cek Multiple Flags (Sequential Override)
        foreach (var req in additionalFlags)
        {
            if (string.IsNullOrEmpty(req.flag)) continue;
            
            bool hasFlag = FlagManager.instance.HasFlag(req.flag);
            
            // Jika flag tidak ada, lewati rule ini
            if (!hasFlag) continue;
            
            // Jika flag ada, terapkan aturan override
            if (req.condition == ConditionType.ShowIfHasFlag) shouldBeActive = true;
            if (req.condition == ConditionType.HideIfHasFlag) shouldBeActive = false;
        }

        gameObject.SetActive(shouldBeActive);
    }
}
