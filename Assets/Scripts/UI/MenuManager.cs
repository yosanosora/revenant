using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public MenuButton[] buttons;

    private int selectedIndex = 0;

    void Start()
    {
        UpdateSelection();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            selectedIndex--;

            if (selectedIndex < 0)
                selectedIndex = buttons.Length - 1;

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            selectedIndex++;

            if (selectedIndex >= buttons.Length)
                selectedIndex = 0;

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            buttons[selectedIndex].Click();
        }
    }

    void UpdateSelection()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetSelected(i == selectedIndex);
        }
    }

    public void Select(MenuButton button)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == button)
            {
                selectedIndex = i;
                UpdateSelection();
                break;
            }
        }
    }
}