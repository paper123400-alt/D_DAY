using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "Dialogue", menuName = "VN/Dialogue")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea(2, 5)]
    public string dialogue;

    public Sprite background;
    public Sprite character;
    public Color NameColor = Color.white;
    public Color dialogColor = Color.white;

    public string bgTrigger;
    public string chrTrigger;
    public string panelTrigger;

    public bool bloom;
    public bool panel;

    public bool audio_ON;
    public bool audio_OFF;

    public AudioClip BGM;
    public AudioClip SFX;

    public bool choice;
    public bool Ending;
    public bool cutscene;
}