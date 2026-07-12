using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class CutsceneAction
{
    [Tooltip("Waktu tunggu (dalam detik) SEBELUM action ini dijalankan")]
    public float delayBeforeAction;
    
    [Tooltip("Event yang akan dijalankan")]
    public UnityEvent action;
}

public class CutsceneSequence : MonoBehaviour
{
    [Header("Sequence Actions")]
    [Tooltip("Daftar event yang akan dieksekusi secara berurutan berdasarkan waktu")]
    public CutsceneAction[] sequence;

    [Header("End Event")]
    [Tooltip("Event yang dijalankan saat SELURUH urutan selesai")]
    public UnityEvent onSequenceEnd;

    public void PlaySequence()
    {
        StopAllCoroutines();
        StartCoroutine(SequenceRoutine());
    }

    private IEnumerator SequenceRoutine()
    {
        foreach (CutsceneAction act in sequence)
        {
            if (act.delayBeforeAction > 0f)
            {
                yield return new WaitForSeconds(act.delayBeforeAction);
            }
            
            act.action?.Invoke();
        }

        onSequenceEnd?.Invoke();
    }
}
