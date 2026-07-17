using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PrologueManager : MonoBehaviour
{
    public DialogueSystem dialogueSystem;
    public Image sceneImage;
    [Tooltip("Isi dengan nama scene selanjutnya (misal: Shoreham)")]
    public string nextSceneToLoad = "";
    [Tooltip("Isi dengan nama titik spawn di scene selanjutnya (misal: playerspawnpoint1)")]
    public string targetSpawnName = "playerspawnpoint1";
    [Header("Audio")]
    [Tooltip("Musik latar yang dimainkan selama prologue")]
    public AudioClip sceneBGM;

    int index = 0;

    List<DialogueLine> prologue = new List<DialogueLine>()
    {
        new DialogueLine { speaker="", imageName="ilustrasi1", text="Long ago, two factions fought endlessly... Knights and Mages." },
        new DialogueLine { speaker="", imageName="ilustrasi2", text="Eventually, they united and formed the Kingdom of Niergard." },

        new DialogueLine { speaker="", imageName="ilustrasi3", text="A boy who longed for peace lived within the kingdom." },
        new DialogueLine { speaker="", imageName="ilustrasi3", text="His name was Lugh Leofard." },

        new DialogueLine { speaker="Klaudia", imageName="ilustrasi3", text="You need to be more careful, Lugh..." },
        new DialogueLine { speaker="Lugh", imageName="ilustrasi3", text="I'm fine, really." },

        new DialogueLine { speaker="", imageName="ilustrasi1", text="But peace did not last..." },
        new DialogueLine { speaker="", imageName="ilustrasi1", text="Midas sought conquest, while Eldrin chose peace." },

        new DialogueLine { speaker="", imageName="ilustrasi1", text="The kingdom fell into chaos." },

        new DialogueLine { speaker="Knight", imageName="ilustrasi4", text="Hand her over." },
        new DialogueLine { speaker="Lugh", imageName="ilustrasi4", text="No." },
        new DialogueLine { speaker="Klaudia", imageName="ilustrasi4", text="I won't leave you!" },

        new DialogueLine { speaker="Midas", imageName="ilustrasi4", text="Step aside." },
        new DialogueLine { speaker="Lugh", imageName="ilustrasi4", text="I won't." },

        new DialogueLine { speaker="", imageName="ilustrasi5", text="The bridge collapsed." },
        new DialogueLine { speaker="Klaudia", imageName="ilustrasi5", text="Lugh!!" },

        new DialogueLine { speaker="", imageName="ilustrasi5", text="He fell into the river..." },

        new DialogueLine { speaker="", imageName="ilustrasi6", text="At sunrise, he was found by a stranger." },

        new DialogueLine { speaker="Aldric", imageName="ilustrasi6", text="You're safe now." },
        new DialogueLine { speaker="Lugh", imageName="ilustrasi6", text="Klaudia..." },

        new DialogueLine { speaker="", imageName="ilustrasi7", text="Lugh swore to stop Midas." }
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

        if (index < prologue.Count)
        {
            ShowCurrentLine();
        }
        else
        {
            Debug.Log("Prologue Selesai");
            if (!string.IsNullOrEmpty(targetSpawnName))
            {
                GameData.targetSpawnPoint = targetSpawnName;
            }
            if (!string.IsNullOrEmpty(nextSceneToLoad))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneToLoad);
            }
        }
    }

    void ShowCurrentLine()
    {
        DialogueLine line = prologue[index];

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