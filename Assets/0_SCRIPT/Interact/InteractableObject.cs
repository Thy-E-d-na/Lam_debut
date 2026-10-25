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


// ----SHOP----- 
//ItemData.cs.

public enum ItemType { Decor, SpeedItem, Fuel }

[Serializable]
public struct ItemData
{
    public int id;
    public string name, describe;
    public ItemType type;
    public int price;
}
public class InteractableItem  : MonoBehaviour
{
   public ItemData data;

}