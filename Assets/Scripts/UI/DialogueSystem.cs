using System.Collections;
using UnityEngine;
using TMPro;

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    public string text;
    public string imageName;
}

public class DialogueSystem : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    public TextMeshProUGUI nameUI;

    public float typingSpeed = 0.03f;

    public AudioSource audioSource;
    public AudioClip typingSound;

    Coroutine typingCoroutine;

    public void ShowLine(DialogueLine line)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        nameUI.text = line.speaker;
        typingCoroutine = StartCoroutine(TypeText(line.text));
    }

    IEnumerator TypeText(string text)
    {
        textUI.text = "";

        foreach (char c in text)
        {
            textUI.text += c;

            if (c != ' ' && Random.value > 0.5f)
                audioSource.PlayOneShot(typingSound);

            yield return new WaitForSeconds(typingSpeed);
        }
    }
}