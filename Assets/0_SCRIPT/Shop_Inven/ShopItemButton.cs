using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopItemButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject highlight;
    private ShopMenuUI shopMenu;
    private int index;
    private TMP_Text label;
    public void Setup(ShopMenuUI menu, int index, string itemName)
    {
        this.shopMenu = menu; 
        this.index = index;
        label = GetComponentInChildren<TMP_Text>(true);
        label.text = itemName;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.clickCount == 1) shopMenu.Select(index);
        if (eventData.clickCount == 2) shopMenu.BuyCurrent();
    }
    public void SetSelected(bool selected)
    {
        highlight.SetActive(selected);
    }
}
