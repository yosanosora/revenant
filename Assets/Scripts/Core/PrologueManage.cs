using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PrologueManager : MonoBehaviour
{
    public DialogueSystem dialogueSystem;
    public Image sceneImage;

    int index = 0;

    List<DialogueLine> prologue = new List<DialogueLine>()
    {
        new DialogueLine { speaker="", imageName="war", text="Long ago, two factions fought endlessly... Knights and Mages." },
        new DialogueLine { speaker="", imageName="union", text="Eventually, they united and formed the Kingdom of Niergard." },

        new DialogueLine { speaker="", imageName="lugh_young", text="A boy who longed for peace lived within the kingdom." },
        new DialogueLine { speaker="", imageName="lugh_train", text="His name was Lugh Leofard." },

        new DialogueLine { speaker="Klaudia", imageName="klaudia_heal", text="You need to be more careful, Lugh..." },
        new DialogueLine { speaker="Lugh", imageName="lugh_smile", text="I'm fine, really." },

        new DialogueLine { speaker="", imageName="conflict", text="But peace did not last..." },
        new DialogueLine { speaker="", imageName="leaders", text="Midas sought conquest, while Eldrin chose peace." },

        new DialogueLine { speaker="", imageName="war", text="The kingdom fell into chaos." },

        new DialogueLine { speaker="Knight", imageName="attack", text="Hand her over." },
        new DialogueLine { speaker="Lugh", imageName="lugh_angry", text="No." },
        new DialogueLine { speaker="Klaudia", imageName="klaudia_worried", text="I won't leave you!" },

        new DialogueLine { speaker="Midas", imageName="midas", text="Step aside." },
        new DialogueLine { speaker="Lugh", imageName="lugh_angry", text="I won't." },

        new DialogueLine { speaker="", imageName="bridge", text="The bridge collapsed." },
        new DialogueLine { speaker="Klaudia", imageName="klaudia_cry", text="Lugh!!" },

        new DialogueLine { speaker="", imageName="river", text="He fell into the river..." },

        new DialogueLine { speaker="", imageName="beach", text="At sunrise, he was found by a stranger." },

        new DialogueLine { speaker="Aldric", imageName="aldric", text="You're safe now." },
        new DialogueLine { speaker="Lugh", imageName="lugh_weak", text="Klaudia..." },

        new DialogueLine { speaker="", imageName="training", text="Lugh swore to stop Midas." }
    };

    void Start()
    {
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

        StartCoroutine(FadeImage());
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