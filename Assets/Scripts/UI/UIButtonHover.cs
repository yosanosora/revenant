using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class UIButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Border Effect")]
    [Tooltip("Objek border yang akan diaktifkan saat kursor masuk dan dimatikan saat kursor keluar")]
    public GameObject borderObject;

    [Header("Text Alpha Effect (Optional)")]
    public TMP_Text buttonText;
    [Range(0f, 1f)] public float idleAlpha = 0.5f;
    [Range(0f, 1f)] public float hoverAlpha = 1f;

    [Header("Scale Effect (Optional)")]
    public float hoverScale = 1.0f; // Setel ke 1.0 agar tidak membesar secara default
    public float scaleSpeed = 12f;
    
    [Header("Sound Effect (Optional)")]
    public string hoverSFXName = "";

    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Start()
    {
        originalScale = transform.localScale;
        if (originalScale == Vector3.zero)
        {
            originalScale = Vector3.one;
        }
        targetScale = originalScale;

        // Cari objek Border secara otomatis di child jika belum di-assign
        if (borderObject == null)
        {
            Transform borderTransform = transform.Find("Border");
            if (borderTransform != null)
            {
                borderObject = borderTransform.gameObject;
            }
        }

        // Cari TextMeshPro secara otomatis di child jika belum di-assign
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TMP_Text>();
        }

        ResetUIState();
    }

    private void Update()
    {
        if (hoverScale != 1.0f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * scaleSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 1. Tampilkan border
        if (borderObject != null)
        {
            borderObject.SetActive(true);
        }

        // 2. Naikkan alpha teks ke maksimum (terang)
        if (buttonText != null)
        {
            Color c = buttonText.color;
            c.a = hoverAlpha;
            buttonText.color = c;
        }

        // 3. Efek Scale (jika disetel > 1.0)
        targetScale = originalScale * hoverScale;
        
        // 4. Efek suara
        if (!string.IsNullOrEmpty(hoverSFXName) && SFXManager.instance != null)
        {
            SFXManager.instance.PlaySFX(hoverSFXName);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetUIState();
    }

    private void OnDisable()
    {
        ResetUIState();
    }

    private void ResetUIState()
    {
        // 1. Sembunyikan border
        if (borderObject != null)
        {
            borderObject.SetActive(false);
        }

        // 2. Turunkan alpha teks ke redup
        if (buttonText != null)
        {
            Color c = buttonText.color;
            c.a = idleAlpha;
            buttonText.color = c;
        }

        // 3. Kembalikan ukuran
        transform.localScale = originalScale;
        targetScale = originalScale;
    }
}
