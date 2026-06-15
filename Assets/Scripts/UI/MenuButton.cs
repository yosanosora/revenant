using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler
{
    public MenuManager manager;

    public Text text;
    public Button button;

    public GameObject arrow;

    private RectTransform rect;
    private Vector2 originalPos;

    private float targetX;

    void Start()
    {
        rect = GetComponent<RectTransform>();

        originalPos = rect.anchoredPosition;

        if (arrow != null)
            arrow.SetActive(false);
    }

    void Update()
    {
        Vector2 pos = rect.anchoredPosition;

        pos.x = Mathf.Lerp(
            pos.x,
            originalPos.x + targetX,
            Time.deltaTime * 12f
        );

        rect.anchoredPosition = pos;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        manager.Select(this);
    }

    public void SetSelected(bool selected)
    {
        Color c = text.color;

        if (selected)
        {
            targetX = 20f;

            c.a = 1f;

            if (arrow != null)
                arrow.SetActive(true);
        }
        else
        {
            targetX = 0f;

            c.a = 0.4f;

            if (arrow != null)
                arrow.SetActive(false);
        }

        text.color = c;
    }

    public void Click()
    {
        button.onClick.Invoke();
    }
}