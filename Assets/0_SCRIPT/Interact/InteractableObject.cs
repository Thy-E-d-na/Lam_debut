using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public string ItemName, Describe;

    public string GetItemName()
    {
        return ItemName;
    }
    public string GetDescription()
    {
        return Describe;
    }
    
}
