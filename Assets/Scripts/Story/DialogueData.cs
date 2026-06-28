using UnityEngine;

[System.Serializable]
public struct StoryDialogueLine
{
    public string speakerName;
    [TextArea(3, 5)]
    public string sentence;
    public Sprite speakerSprite;
}

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Game/Dialogue")]
public class DialogueData : ScriptableObject
{
    public StoryDialogueLine[] lines;
}
