using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    [Header("UI Components")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;

    [Header("Settings")]
    public float typingSpeed = 0.02f;
    public AudioSource audioSource;
    public AudioClip typingSound;

    private Queue<StoryDialogueLine> sentences;
    private bool isTyping = false;
    private string currentSentence = "";
    private Coroutine typingCoroutine;

    private PlayerController playerController;
    private System.Action onDialogueEndCallback;

    void Awake()
    {
        if (instance == null) instance = this;
        sentences = new Queue<StoryDialogueLine>();
        
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueData dialogue, PlayerController player = null, System.Action onEnd = null)
    {
        playerController = player;
        onDialogueEndCallback = onEnd;
        
        if (playerController != null)
        {
            playerController.StopMovement();
            playerController.enabled = false;
        }

        dialoguePanel.SetActive(true);
        sentences.Clear();

        foreach (StoryDialogueLine line in dialogue.lines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }

        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        StoryDialogueLine line = sentences.Dequeue();
        
        if (nameText != null) nameText.text = line.speakerName;
        
        if (portraitImage != null)
        {
            if (line.speakerSprite != null)
            {
                portraitImage.sprite = line.speakerSprite;
                portraitImage.gameObject.SetActive(true);
            }
            else
            {
                portraitImage.gameObject.SetActive(false);
            }
        }

        currentSentence = line.sentence;
        typingCoroutine = StartCoroutine(TypeSentence(line.sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            
            if (audioSource != null && typingSound != null && letter != ' ' && Random.value > 0.5f)
            {
                audioSource.PlayOneShot(typingSound);
            }

            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        
        if (playerController != null)
        {
            playerController.enabled = true;
        }

        onDialogueEndCallback?.Invoke();
        onDialogueEndCallback = null;
    }

    void Update()
    {
        if (dialoguePanel != null && dialoguePanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                DisplayNextSentence();
            }
        }
    }
}
