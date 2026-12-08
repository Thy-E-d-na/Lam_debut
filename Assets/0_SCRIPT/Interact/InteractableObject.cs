using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private SoundData interactSound;
    public string ItemName, Describe;
    public SoundData InteractSound { get => interactSound; }
    public string GetItemName()
    {
        return ItemName;
    }
    public virtual string GetDescription()
    {
        return Describe;
    }
}


