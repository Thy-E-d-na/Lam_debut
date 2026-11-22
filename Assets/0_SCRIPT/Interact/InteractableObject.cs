using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public string ItemName, Describe;

    public string GetItemName()
    {
        return ItemName;
    }
    public virtual string GetDescription()
    {
        return Describe;
    }
}


