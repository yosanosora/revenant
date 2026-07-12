using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class CutsceneActor : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    [Tooltip("Kosongkan jika NPC ini tidak punya parameter animasi jalan")]
    public string movingAnimBool = "isMoving";
    
    [Header("Events & Flags")]
    public UnityEvent onMoveFinished;
    
    [Tooltip("Kosongkan jika tidak perlu")]
    public string flagToSetOnFinish = "";

    private Animator anim;
    private Rigidbody2D rb;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        
        rb = GetComponent<Rigidbody2D>();
    }

    public void MoveToPoint(Transform targetPoint)
    {
        if (targetPoint == null) return;
        StopAllCoroutines();
        StartCoroutine(MoveRoutine(targetPoint.position));
    }
    
    public void MoveToPoint(GameObject targetObject)
    {
        if (targetObject != null) MoveToPoint(targetObject.transform);
    }
    
    public void PlayAnimation(string triggerName)
    {
        if (anim != null) anim.SetTrigger(triggerName);
    }

    private IEnumerator MoveRoutine(Vector3 targetPos)
    {
        NpcController npc = GetComponent<NpcController>();
        if (npc != null) npc.enabled = false;

        if (anim != null && !string.IsNullOrEmpty(movingAnimBool))
            anim.SetBool(movingAnimBool, true);
        
        if (targetPos.x > transform.position.x)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (targetPos.x < transform.position.x)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

        while (Vector2.Distance(transform.position, targetPos) > 0.1f)
        {
            Vector3 newPos = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            
            if (rb != null)
            {
                rb.MovePosition(newPos);
            }
            else
            {
                transform.position = newPos;
            }
            
            yield return null;
        }

        if (anim != null && !string.IsNullOrEmpty(movingAnimBool))
            anim.SetBool(movingAnimBool, false);

        if (npc != null) npc.enabled = true;

        onMoveFinished?.Invoke();

        if (!string.IsNullOrEmpty(flagToSetOnFinish) && FlagManager.instance != null)
        {
            FlagManager.instance.SetFlag(flagToSetOnFinish);
        }
    }
}
