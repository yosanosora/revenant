using UnityEngine;

public class UIReferences : MonoBehaviour
{
    public static UIReferences instance;

    [Header("Global UI References")]
    public GameObject loadingPanel;
    public GameObject fadePanel;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
}
