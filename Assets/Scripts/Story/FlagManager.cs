using UnityEngine;
using System.Collections.Generic;

public class FlagManager : MonoBehaviour
{
    public static FlagManager instance;
    public static event System.Action<string> OnFlagChanged;

    private HashSet<string> flags = new HashSet<string>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void SetFlag(string flagId)
    {
        if (string.IsNullOrEmpty(flagId)) return;
        
        if (!flags.Contains(flagId))
        {
            flags.Add(flagId);
            Debug.Log("Flag Set: " + flagId);
            OnFlagChanged?.Invoke(flagId);
            // TODO: SAVE DATA
        }
    }

    public bool HasFlag(string flagId)
    {
        if (string.IsNullOrEmpty(flagId)) return false;
        return flags.Contains(flagId);
    }

    public List<string> GetFlags()
    {
        return new List<string>(flags);
    }

    public void SetFlags(List<string> savedFlags)
    {
        flags.Clear();
        if (savedFlags != null)
        {
            foreach (var flag in savedFlags)
            {
                flags.Add(flag);
            }
        }
    }
}
