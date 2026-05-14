using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class Dialogue
{
    public string name;
    public Image avatar;

    [TextArea(3, 10)]
    public string[] sentences;
}
