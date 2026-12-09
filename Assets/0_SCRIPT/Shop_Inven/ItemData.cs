using UnityEngine;
public enum ItemType 
{ 
    Decor, 
    SpeedItem, 
    Fuel,
    FishingRod,
    Bubble,
}

[CreateAssetMenu(fileName = "New Item",
                 menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public int id;
    public string itemName;

    [TextArea]
    public string description;

    [Header("Visual")]
    public Sprite icon;

    [Header("Stack")]
    public bool stackable = true;
    public int maxStack;

    [Header("Value")]
    public int price;

    public ItemType type;

    [Header("Sound")]
    public SoundData useSound;

}
