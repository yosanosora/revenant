using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public DialogueSystem dialogueSystem;
    public Image sceneImage;
    [Tooltip("Isi dengan nama scene selanjutnya (misal: Shoreham)")]
    public string nextSceneToLoad = "";
    [Header("Audio")]
    [Tooltip("Musik latar yang dimainkan selama ending")]
    public AudioClip sceneBGM;

    int index = 0;

    List<DialogueLine> endingLines = new List<DialogueLine>()
    {
        new DialogueLine { speaker="", imageName="final", text="With Midas defeated, the Knight faction finally surrendered." },
        new DialogueLine { speaker="", imageName="final", text="Peace returned to the Kingdom of Niergard once more." },
        new DialogueLine { speaker="", imageName="final", text="The people celebrated as cities across the kingdom came back to life." },

        new DialogueLine { speaker="", imageName="final", text="Alden returned to Shoreham and embraced the quiet life he once knew." },
        new DialogueLine { speaker="", imageName="final", text="Eleanor remained a knight and became the leader of Valeria." },

        new DialogueLine { speaker="", imageName="final", text="Klaudia succeeded Eldrin as the leader of the Mage faction." },
        new DialogueLine { speaker="", imageName="final", text="She devoted herself to rebuilding trust between Mages and Knights." },

        new DialogueLine { speaker="", imageName="final", text="Lugh became the new leader of the Knight faction." },
        new DialogueLine { speaker="", imageName="final", text="He chose not to seek power... but to guide others toward peace." },

        new DialogueLine { speaker="", imageName="final", text="Though old wounds had yet to heal, hope had begun to bloom." },
        new DialogueLine { speaker="", imageName="final", text="Perhaps one day... Knights and Mages would truly stand together." },
        new DialogueLine { speaker="", imageName="final", text="And so, a new chapter for Niergard began." },
    };

    void Start()
    {
        if (sceneBGM != null && MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic(sceneBGM);
        }
        ShowCurrentLine();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    void NextLine()
    {
        index++;

        if (index < endingLines.Count)
        {
            ShowCurrentLine();
        }
        else
        {
            Debug.Log("Ending Selesai");
            if (!string.IsNullOrEmpty(nextSceneToLoad))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneToLoad);
            }
        }
    }

    void ShowCurrentLine()
    {
        DialogueLine line = endingLines[index];

        dialogueSystem.ShowLine(line);
        ChangeImage(line.imageName);
    }

    void ChangeImage(string imageName)
    {
        Sprite newSprite = Resources.Load<Sprite>("Images/" + imageName);
        sceneImage.sprite = newSprite;

        // StartCoroutine(FadeImage());
    }

    IEnumerator FadeImage()
    {
        Color c = sceneImage.color;
        c.a = 0;
        sceneImage.color = c;

        while (c.a < 1)
        {
            c.a += Time.deltaTime * 2;
            sceneImage.color = c;
            yield return null;
        }
    }
}