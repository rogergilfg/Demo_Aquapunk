using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public int speakerID;
    [TextArea(2, 5)] public string text;
}
