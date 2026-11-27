using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    public ItemData Item { get; private set; }
    public void SetItem(ItemData item)
    {
        Item = item;
        icon.sprite = item.icon;
        icon.gameObject.SetActive(item.icon != null);
    }
    public void Clear()
    {
        Item = null;
        icon.gameObject.SetActive(false);
       
    }
}
