using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class EnemyWave
{
    public GameObject[] enemiesToSpawn;
    public Transform[] spawnPoints;
}

public class BattleEncounter : MonoBehaviour
{
    [Header("Trigger Settings")]
    [Tooltip("Jika dicentang, pertarungan baru mulai saat player menyentuh kotak Trigger (Collider2D isTrigger) di objek ini.")]
    public bool requirePlayerTrigger = false;

    [Header("Combat Settings")]
    [Tooltip("Masukkan GameObject Canvas/Healthbar Player di sini")]
    public GameObject combatUI;
    
    [Header("Wave Settings (Opsional)")]
    [Tooltip("Kosongkan jika hanya ingin melawan bos")]
    public EnemyWave[] waves;
    public float delayBetweenWaves = 1.5f;
    [Tooltip("Jeda kemunculan antar musuh dalam satu wave")]
    public float delayBetweenSpawns = 1.0f;
    [Tooltip("Acak posisi spawn agar musuh tidak menumpuk sempurna")]
    public Vector2 spawnScatter = new Vector2(0.5f, 0f);

    [Header("Boss Settings (Opsional)")]
    [Tooltip("Kosongkan jika hanya ingin wave biasa")]
    public GameObject bossPrefab;
    public Transform bossSpawnPoint;

    [Header("Mid-Battle Cutscene (Opsional)")]
    [Tooltip("Prefab NPC/Aktor (bukan musuh asli) untuk jalan & dialog sebelum bos asli muncul")]
    public GameObject bossCutsceneActor;
    public Transform bossCutsceneSpawnPoint;
    public Transform bossCutsceneWalkToPoint;
    public float bossCutsceneWalkSpeed = 2f;
    [Tooltip("Dialog yang dimainkan sebelum boss menyerang")]
    public DialogueData bossIntroDialogue;

    [Header("End Encounter")]
    public UnityEvent onEncounterEnd;
    [Tooltip("Isi dengan nama scene (misal: 'Ending') untuk pindah scene setelah battle selesai")]
    public string nextSceneToLoad = "";
    [Tooltip("Waktu tunggu setelah musuh terakhir mati sebelum pindah scene")]
    public float delayBeforeNextScene = 2f;
    [Tooltip("Apakah menggunakan efek fade out sebelum pindah scene?")]
    public bool useFadeOut = true;
    public float fadeDuration = 1f;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private GameObject spawnedBossInstance;
    private GameObject playerObj;
    private bool hasStarted = false;

    void OnEnable()
    {
        hasStarted = false;
        if (!requirePlayerTrigger)
        {
            StartCoroutine(DelayedStart());
        }
    }

    private IEnumerator DelayedStart()
    {
        yield return null;
        if (!hasStarted)
        {
            hasStarted = true;
            StartCoroutine(EncounterRoutine());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (requirePlayerTrigger && !hasStarted && other.CompareTag("Player"))
        {
            hasStarted = true;
            StartCoroutine(EncounterRoutine());
        }
    }

    private IEnumerator EncounterRoutine()
    {
        if (combatUI != null) combatUI.SetActive(true);
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null) pc.SetWeapon(true);
        }

        if (waves != null && waves.Length > 0)
        {
            for (int i = 0; i < waves.Length; i++)
            {
                yield return StartCoroutine(SpawnWave(waves[i]));
                yield return StartCoroutine(WaitForEnemiesToDie());
                yield return new WaitForSeconds(delayBetweenWaves);
            }
        }

        if (bossCutsceneActor != null && bossCutsceneSpawnPoint != null)
        {
            // Bekukan player
            if (playerObj != null)
            {
                PlayerController pc = playerObj.GetComponent<PlayerController>();
                if (pc != null) { pc.StopMovement(); pc.enabled = false; }
            }

            // Munculkan aktor cutscene
            GameObject actor = Instantiate(bossCutsceneActor, bossCutsceneSpawnPoint.position, Quaternion.identity);
            
            // Jalan ke titik tujuan
            if (bossCutsceneWalkToPoint != null)
            {
                Animator actAnim = actor.GetComponent<Animator>();
                if (actAnim == null) actAnim = actor.GetComponentInChildren<Animator>();

                if (actAnim != null) actAnim.SetBool("isMoving", true);

                // Hadapkan aktor ke arah target
                Vector3 dir = bossCutsceneWalkToPoint.position - actor.transform.position;
                Vector3 scale = actor.transform.localScale;
                if (dir.x > 0) scale.x = Mathf.Abs(scale.x);
                else if (dir.x < 0) scale.x = -Mathf.Abs(scale.x);
                actor.transform.localScale = scale;

                while (Vector2.Distance(actor.transform.position, bossCutsceneWalkToPoint.position) > 0.1f)
                {
                    actor.transform.position = Vector2.MoveTowards(actor.transform.position, bossCutsceneWalkToPoint.position, bossCutsceneWalkSpeed * Time.deltaTime);
                    yield return null;
                }
                
                if (actAnim != null) actAnim.SetBool("isMoving", false);
            }

            // Mulai Dialog
            if (bossIntroDialogue != null && DialogueManager.instance != null)
            {
                bool dialogueFinished = false;
                DialogueManager.instance.StartDialogue(bossIntroDialogue, playerObj != null ? playerObj.GetComponent<PlayerController>() : null, () => 
                {
                    dialogueFinished = true;
                });

                while (!dialogueFinished)
                {
                    yield return null;
                }
            }

            // Hancurkan aktor cutscene
            Destroy(actor);
            
            // Lepaskan player (untuk berjaga-jaga jika dialogue tidak melepasnya)
            if (playerObj != null)
            {
                PlayerController pc = playerObj.GetComponent<PlayerController>();
                if (pc != null) pc.enabled = true;
            }
        }

        if (bossPrefab != null && bossSpawnPoint != null)
        {
            spawnedBossInstance = Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
            activeEnemies.Clear();
            activeEnemies.Add(spawnedBossInstance);
            yield return StartCoroutine(WaitForEnemiesToDie());
        }

        onEncounterEnd?.Invoke();

        if (!string.IsNullOrEmpty(nextSceneToLoad))
        {
            if (delayBeforeNextScene > 0)
            {
                yield return new WaitForSeconds(delayBeforeNextScene);
            }

            if (useFadeOut)
            {
                yield return StartCoroutine(Fade(1));
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneToLoad);
        }
    }

    private IEnumerator Fade(float target)
    {
        if (UIReferences.instance == null || UIReferences.instance.fadePanel == null) yield break;
        CanvasGroup cg = UIReferences.instance.fadePanel.GetComponent<CanvasGroup>();

        if (target > 0) cg.blocksRaycasts = true;

        float start = cg.alpha;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, target, time / fadeDuration);
            yield return null;
        }

        cg.alpha = target;

        if (target == 0) cg.blocksRaycasts = false;
    }

    private IEnumerator SpawnWave(EnemyWave wave)
    {
        activeEnemies.Clear();
        for (int i = 0; i < wave.enemiesToSpawn.Length; i++)
        {
            if (wave.enemiesToSpawn[i] != null)
            {
                Transform sp = transform;
                if (wave.spawnPoints != null && wave.spawnPoints.Length > 0)
                {
                    int spIndex = i % wave.spawnPoints.Length;
                    if (wave.spawnPoints[spIndex] != null)
                    {
                        sp = wave.spawnPoints[spIndex];
                    }
                }
                
                Vector3 randomOffset = new Vector3(
                    Random.Range(-spawnScatter.x, spawnScatter.x), 
                    Random.Range(-spawnScatter.y, spawnScatter.y), 
                    0);

                GameObject enemy = Instantiate(wave.enemiesToSpawn[i], sp.position + randomOffset, Quaternion.identity);
                activeEnemies.Add(enemy);
                
                if (delayBetweenSpawns > 0)
                {
                    yield return new WaitForSeconds(delayBetweenSpawns);
                }
            }
        }
    }

    private IEnumerator WaitForEnemiesToDie()
    {
        bool enemiesAlive = true;
        while (enemiesAlive)
        {
            enemiesAlive = false;
            foreach (var enemy in activeEnemies)
            {
                if (enemy != null)
                {
                    HealthSystem hs = enemy.GetComponent<HealthSystem>();
                    if (hs != null && hs.currentHP > 0)
                    {
                        enemiesAlive = true;
                        break;
                    }
                }
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    /// <summary>
    /// Panggil fungsi ini lewat UnityEvent (misal di CutsceneSequence) untuk menghapus mayat boss.
    /// </summary>
    public void DestroyBossCorpse()
    {
        if (spawnedBossInstance != null)
        {
            Destroy(spawnedBossInstance);
            spawnedBossInstance = null;
        }
    }
}