using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject characterPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject skillPanel;
    [SerializeField] private GameObject systemPanel;

    [Header("Tab Borders")]
    [SerializeField] private GameObject characterBorder;
    [SerializeField] private GameObject inventoryBorder;
    [SerializeField] private GameObject skillBorder;
    [SerializeField] private GameObject systemBorder;

    private void Start()
    {
        OpenCharacter();
    }

    private void HideAllPanels()
    {
        characterPanel.SetActive(false);
        inventoryPanel.SetActive(false);
        skillPanel.SetActive(false);
        systemPanel.SetActive(false);
    }

    private void HideAllBorders()
    {
        characterBorder.SetActive(false);
        inventoryBorder.SetActive(false);
        skillBorder.SetActive(false);
        systemBorder.SetActive(false);
    }

    public void OpenCharacter()
    {
        HideAllPanels();
        HideAllBorders();

        characterPanel.SetActive(true);
        characterBorder.SetActive(true);
    }

    public void OpenInventory()
    {
        HideAllPanels();
        HideAllBorders();

        inventoryPanel.SetActive(true);
        inventoryBorder.SetActive(true);
    }

    public void OpenSkill()
    {
        HideAllPanels();
        HideAllBorders();

        skillPanel.SetActive(true);
        skillBorder.SetActive(true);
    }

    public void OpenSystem()
    {
        HideAllPanels();
        HideAllBorders();

        systemPanel.SetActive(true);
        systemBorder.SetActive(true);
    }
}