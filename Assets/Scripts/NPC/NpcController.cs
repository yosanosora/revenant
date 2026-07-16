using UnityEngine;
using UnityEngine.Events;
using System.Collections;

[System.Serializable]
public class NpcAnimationSequence
{
    public string sequenceName;
    public bool isLooping = false;
    public NpcAnimationStep[] steps;
}

[System.Serializable]
public class NpcAnimationStep
{
    [UnityEngine.Serialization.FormerlySerializedAs("triggerName")]
    [Tooltip("Nama State (kotak) di Animator (misal: attack, Idle)")]
    public string stateName;
    public float delayBefore;
}

public enum NpcMovementType { Static, Patrol }

public class NpcController : MonoBehaviour
{
    [Header("Animation Sequences")]
    [Tooltip("Isi dengan nama sequence untuk diputar otomatis berulang")]
    public string autoPlaySequenceName;
    public NpcAnimationSequence[] animSequences;

    [Header("Movement Settings")]
    public NpcMovementType movementType;
    public string defaultAnimationState = "Idle";
    
    [Header("Patrol Settings")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    public float waitTimeAtPoint = 2f;

    [Header("Interaction Settings")]
    public bool isInteractable = false;
    public float interactionRadius = 2f;
    [Tooltip("Titik khusus untuk memunculkan ikon reaksi (!, ?, Zzz). Jika kosong, akan otomatis 1.5 unit di atas NPC.")]
    public Transform reactionPoint;
    public GameObject interactionPromptIcon;
    public DialogueData dialogueData;
    public UnityEvent onInteract;

    private Animator anim;
    private Transform currentTarget;
    private float waitTimer;
    private bool isWaiting;
    private Transform player;
    private bool playerInRange;

    void Start()
    {
        anim = GetComponent<Animator>();
        
        if (anim != null && !string.IsNullOrEmpty(defaultAnimationState))
        {
            anim.Play(defaultAnimationState);
        }

        if (movementType == NpcMovementType.Patrol)
        {
            currentTarget = pointB;
            if (anim != null) anim.SetBool("isMoving", true);
        }

        if (interactionPromptIcon != null)
        {
            interactionPromptIcon.SetActive(false);
        }

        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null) player = pObj.transform;

        if (!string.IsNullOrEmpty(autoPlaySequenceName))
        {
            PlayAnimSequence(autoPlaySequenceName);
        }
    }

    void Update()
    {
        HandleMovement();
        HandleInteraction();
    }

    private bool isAnimationOverridden = false;

    public void PlayOverrideAnimation(string stateName)
    {
        if (anim != null)
        {
            isAnimationOverridden = true;
            anim.Play(stateName);
        }
    }

    public void ClearOverrideAnimation()
    {
        isAnimationOverridden = false;
        if (anim != null && movementType == NpcMovementType.Static && !string.IsNullOrEmpty(defaultAnimationState))
        {
            anim.Play(defaultAnimationState);
        }
    }

    public void PlayAnimSequence(string seqName)
    {
        if (animSequences == null || string.IsNullOrEmpty(seqName)) return;
        string cleanName = seqName.Trim();
        foreach (var seq in animSequences)
        {
            if (seq.sequenceName != null && seq.sequenceName.Trim() == cleanName)
            {
                StartCoroutine(RunAnimSequence(seq));
                return;
            }
        }
        Debug.LogWarning($"Anim Sequence '{cleanName}' tidak ditemukan di NPC {gameObject.name}");
    }

    private IEnumerator RunAnimSequence(NpcAnimationSequence seq)
    {
        isAnimationOverridden = (movementType != NpcMovementType.Static);
        
        do
        {
            foreach (var step in seq.steps)
            {
                if (step.delayBefore > 0)
                    yield return new WaitForSeconds(step.delayBefore);
                
                if (anim != null && !string.IsNullOrEmpty(step.stateName))
                {
                    if (movementType == NpcMovementType.Static)
                    {
                        defaultAnimationState = step.stateName;
                    }
                    else
                    {
                        anim.Play(step.stateName);
                    }
                }
            }
        } while (seq.isLooping);

        isAnimationOverridden = false;
    }

    public void ShowReaction(GameObject reactionPrefab)
    {
        if (reactionPrefab != null)
        {
            Vector3 pos = reactionPoint != null ? reactionPoint.position : transform.position + Vector3.up * 1.5f;
            GameObject react = Instantiate(reactionPrefab, pos, Quaternion.identity);
            Destroy(react, 2f);
        }
    }

    public void ShowStandardReaction(string reactionName)
    {
        if (CutsceneDirector.instance != null)
        {
            GameObject prefab = CutsceneDirector.instance.GetReactionPrefab(reactionName);
            if (prefab != null)
            {
                ShowReaction(prefab);
            }
            else
            {
                Debug.LogWarning("Standard reaction '" + reactionName + "' tidak ditemukan di CutsceneDirector!");
            }
        }
    }

    public void FaceRight()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    public void FaceLeft()
    {
        Vector3 scale = transform.localScale;
        scale.x = -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    public void FlipDirection()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    void HandleMovement()
    {
        if (isAnimationOverridden) return;

        if (movementType == NpcMovementType.Static)
        {
            if (anim != null && !string.IsNullOrEmpty(defaultAnimationState))
            {
                if (!anim.GetCurrentAnimatorStateInfo(0).IsName(defaultAnimationState))
                {
                    anim.Play(defaultAnimationState);
                }
            }
            return;
        }

        if (DialogueManager.instance != null && DialogueManager.instance.dialoguePanel.activeInHierarchy)
        {
            if (anim != null) anim.SetBool("isMoving", false);
            return;
        }

        if (pointA == null || pointB == null) return;

        if (isWaiting)
        {
            if (anim != null) anim.SetBool("isMoving", false);
            waitTimer -= Time.deltaTime;
            
            if (waitTimer <= 0)
            {
                isWaiting = false;
                currentTarget = (currentTarget == pointA) ? pointB : pointA;
                
                if (anim != null) anim.SetBool("isMoving", true);
                
                Vector2 direction = currentTarget.position - transform.position;
                if (direction.x > 0)
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                else
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            isWaiting = true;
            waitTimer = waitTimeAtPoint;
        }
    }

    void HandleInteraction()
    {
        // Re-resolve player reference if it was destroyed (due to DontDestroyOnLoad duplication)
        if (player == null)
        {
            if (PlayerSetup.instance != null)
            {
                player = PlayerSetup.instance.transform;
            }
            else
            {
                GameObject pObj = GameObject.FindGameObjectWithTag("Player");
                if (pObj != null) player = pObj.transform;
            }
        }

        if (!isInteractable || player == null)
        {
            if (interactionPromptIcon != null && interactionPromptIcon.activeSelf) 
                interactionPromptIcon.SetActive(false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        playerInRange = (distance <= interactionRadius);

        if (interactionPromptIcon != null)
        {
            interactionPromptIcon.SetActive(playerInRange);
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"[NpcController] Menekan E! GameObject: {gameObject.name}, dialogueData: {(dialogueData != null ? dialogueData.name : "NULL")}, onInteract listeners: {onInteract?.GetPersistentEventCount()}");
            if (DialogueManager.instance != null && DialogueManager.instance.dialoguePanel.activeInHierarchy) return;

            if (dialogueData != null && DialogueManager.instance != null)
            {
                PlayerController pController = player.GetComponent<PlayerController>();
                DialogueManager.instance.StartDialogue(dialogueData, pController);
            }

            onInteract?.Invoke();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (isInteractable)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }

        if (movementType == NpcMovementType.Patrol && pointA != null && pointB != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.3f);
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
        }
    }
}