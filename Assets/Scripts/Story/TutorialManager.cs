using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public enum TutorialState { WaitMove, WaitJump, WaitAttack, Combat, Finished }
    public TutorialState currentState = TutorialState.WaitMove;

    [Header("UI Settings")]
    public TextMeshProUGUI tutorialText;
    
    [Header("Combat Setup")]
    public EnemyAI tutorialNPC_AI;
    public HealthSystem npcHealth;
    [HideInInspector] public HealthSystem playerHealth;

    private HealthSystem GetPlayerHealth()
    {
        if (playerHealth != null) return playerHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerHealth = p.GetComponent<HealthSystem>();
        return playerHealth;
    }

    [Header("Story")]
    public DialogueData winDialogue;
    public DialogueData loseDialogue;
    public string flagToSet = "Tutorial_Done";
    public GameObject fadePanel;
    public GameObject[] tutorialBorders;

    void Start()
    {        
        if (FlagManager.instance != null && FlagManager.instance.HasFlag(flagToSet))
        {
            if (tutorialBorders != null)
            {
                foreach (GameObject border in tutorialBorders)
                {
                    if (border != null) border.SetActive(false);
                }
            }
            tutorialText.gameObject.SetActive(false);
            gameObject.SetActive(false);
            return;
        }

        if (tutorialBorders != null)
        {
            foreach (GameObject border in tutorialBorders)
            {
                if (border != null) border.SetActive(true);
            }
        }

        if (tutorialNPC_AI != null) tutorialNPC_AI.enabled = false;        
        UpdateTutorialUI();
    }

    void Update()
    {
        if (currentState == TutorialState.Finished) return;

        if (DialogueManager.instance != null && DialogueManager.instance.dialoguePanel.activeInHierarchy) return;

        if (currentState == TutorialState.Combat)
        {
            if (npcHealth != null && npcHealth.currentHP <= 0)
            {
                OnNPCDefeated();
                return;
            }
            
            HealthSystem ph = GetPlayerHealth();
            if (ph != null && ph.currentHP <= 0)
            {
                OnPlayerDefeated();
                return;
            }
        }

        switch (currentState)
        {
            case TutorialState.WaitMove:
                if (Mathf.Abs(Input.GetAxis("Horizontal")) > 0)
                {
                    ChangeState(TutorialState.WaitJump);
                }
                break;

            case TutorialState.WaitJump:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    ChangeState(TutorialState.WaitAttack);
                }
                break;

            case TutorialState.WaitAttack:
                HealthSystem ph = GetPlayerHealth();
                
                if (ph != null)
                {
                    ph.isTutorialTarget = true;
                    PlayerController pc = ph.GetComponent<PlayerController>();
                    if (pc != null) pc.SetWeapon(true);
                }
                
                if (Input.GetMouseButtonDown(0))
                {
                    ChangeState(TutorialState.Combat);
                }
                break;
        }
    }

    void ChangeState(TutorialState newState)
    {
        currentState = newState;
        UpdateTutorialUI();

        if (currentState == TutorialState.Combat)
        {
            if (tutorialNPC_AI != null) tutorialNPC_AI.enabled = true;
            if (npcHealth != null) npcHealth.isTutorialTarget = true;
        }
    }

    void UpdateTutorialUI()
    {
        if (tutorialText == null) return;

        switch (currentState)
        {
            case TutorialState.WaitMove:
                tutorialText.text = "Press A / D to Move";
                tutorialText.gameObject.SetActive(true);
                break;
            case TutorialState.WaitJump:
                tutorialText.text = "Press Space to Jump";
                tutorialText.gameObject.SetActive(true);
                break;
            case TutorialState.WaitAttack:
                tutorialText.text = "Click Left Mouse Button to Attack";
                tutorialText.gameObject.SetActive(true);
                break;
            case TutorialState.Combat:
                tutorialText.text = "Defeat Alden!";
                tutorialText.gameObject.SetActive(true);
                break;
            case TutorialState.Finished:
                tutorialText.gameObject.SetActive(false);
                break;
        }
    }

    public void OnNPCDefeated()
    {
        if (currentState != TutorialState.Combat) return;

        if (tutorialNPC_AI != null) tutorialNPC_AI.enabled = false; 
        
        currentState = TutorialState.Finished;
        UpdateTutorialUI();
        
        StartCoroutine(EndTutorialSequence(winDialogue));
    }

    public void OnPlayerDefeated()
    {
        if (currentState != TutorialState.Combat) return;

        if (tutorialNPC_AI != null) tutorialNPC_AI.enabled = false;

        currentState = TutorialState.Finished;
        UpdateTutorialUI();

        StartCoroutine(EndTutorialSequence(loseDialogue));
    }

    System.Collections.IEnumerator EndTutorialSequence(DialogueData dialogue)
    {
        if (dialogue != null && DialogueManager.instance != null)
        {
            PlayerController pController = null;
            HealthSystem ph = GetPlayerHealth();
            if (ph != null) pController = ph.GetComponent<PlayerController>();
            
            DialogueManager.instance.StartDialogue(dialogue, pController);

            yield return null;

            while (DialogueManager.instance.dialoguePanel.activeInHierarchy)
            {
                yield return null;
            }
        }

        CanvasGroup cg = null;
        if (UIReferences.instance != null && UIReferences.instance.fadePanel != null)
        {
            cg = UIReferences.instance.fadePanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = UIReferences.instance.fadePanel.AddComponent<CanvasGroup>();

            float t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(0, 1, t);
                yield return null;
            }
            cg.alpha = 1f;
        }

        if (FlagManager.instance != null) FlagManager.instance.SetFlag(flagToSet);

        if (npcHealth != null) npcHealth.isTutorialTarget = false;

        HealthSystem pHealth = GetPlayerHealth();
        if (pHealth != null)
        {
            pHealth.isTutorialTarget = false;
            PlayerController pc = pHealth.GetComponent<PlayerController>();
            if (pc != null) pc.SetWeapon(false);

            // Jika darah player <= 0 (kalah), hidupkan kembali dan pulihkan ke 85% HP
            if (pHealth.currentHP <= 0)
            {
                pHealth.Revive(0.85f);
            }
        }

        if (tutorialBorders != null)
        {
            foreach (GameObject border in tutorialBorders)
            {
                if (border != null) border.SetActive(false);
            }
        }

        yield return new WaitForSeconds(0.5f);

        if (cg != null)
        {
            float t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(1, 0, t);
                yield return null;
            }
            cg.alpha = 0f;
        }
    }
}
