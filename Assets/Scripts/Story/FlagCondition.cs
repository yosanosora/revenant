using UnityEngine;

public class FlagCondition : MonoBehaviour
{
    public enum ConditionType { ShowIfHasFlag, HideIfHasFlag }

    [Header("Flag Setup")]
    public string targetFlag;
    public ConditionType condition;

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
        }
    }

    public void Evaluate()
    {
        if (FlagManager.instance == null || string.IsNullOrEmpty(targetFlag)) return;

        bool hasFlag = FlagManager.instance.HasFlag(targetFlag);

        if (condition == ConditionType.ShowIfHasFlag)
        {
            gameObject.SetActive(hasFlag);
        }
        else if (condition == ConditionType.HideIfHasFlag)
        {
            gameObject.SetActive(!hasFlag);
        }
    }
}
