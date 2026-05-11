using UnityEngine;

[CreateAssetMenu(fileName = "DialogObject", menuName = "Scriptable Objects/DialogObject")]
public class DialogObject : ScriptableObject
{
    public string speakerName;
    [TextArea]
    public string dialog;
    public Sprite dialogPortrait;
}
