using UnityEngine;
using UnityEngine.Events;

public enum NpcMovementType { Static, Patrol }

public class NpcController : MonoBehaviour
{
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
    }

    void Update()
    {
        HandleMovement();
        HandleInteraction();
    }

    void HandleMovement()
    {
        if (movementType == NpcMovementType.Static) return;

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
                    transform.localScale = new Vector3(1, 1, 1);
                else
                    transform.localScale = new Vector3(-1, 1, 1);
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