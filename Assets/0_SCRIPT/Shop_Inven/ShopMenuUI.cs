using System;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public struct ShopEntry
{
    public ItemData item;
    public GameObject previewModel;
    //[TextArea] public string merchantLine;
}
public class ShopMenuUI : MonoBehaviour
{
    [SerializeField] private ShopEntry[] entries;
    [SerializeField] private Transform listContent;
    [SerializeField] private ShopItemButton itemBtn;
    [SerializeField] private TMP_Text describeText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text notEnoughText;
    [SerializeField] private Camera previewCam;
    private int selectedIndex = -1;
    private List<ShopItemButton> buttons = new List<ShopItemButton>();
    [SerializeField] private GameObject pnl;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private int minBuy = 1;
    [SerializeField] private int maxBuy = 5;
    private int targetBuy;
    private int buyCount;
    private bool hasSpoken;
    private void Start()
    {
        pnl.SetActive(false);
        BuildList();
        targetBuy = UnityEngine.Random.Range(minBuy, maxBuy + 1);
        previewCam.enabled = false;
    }
    public void Open()
    {
        if (pnl.activeInHierarchy) return;
        pnl.SetActive(true);
        GameMngt.gmInstance.SetInteractMenuOpen(true);
        if (entries.Length > 0)
        {
            previewCam.enabled = true;
            Select(0);
        }
    }
    public void Close()
    {
        previewCam.enabled = false;
        ShowPreview(-1);
        pnl.SetActive(false);
        GameMngt.gmInstance.SetInteractMenuOpen(false);
    }
    private void BuildList()
    {
        for (int i = 0; i < entries.Length; i++)
        {
            var btn = Instantiate(itemBtn, listContent);
            btn.Setup(this, i, entries[i].item.itemName);
            buttons.Add(btn);
        }
    }
    public void Select(int index)
    {
        selectedIndex = index;
        ShowPreview(index);
        for (int i = 0; i < buttons.Count;i++)
        {
            buttons[i].SetSelected(i == index);
        }
        RefreshInfo();
    }
    private void RefreshInfo()
    {
        coinsText.text = "Coins: " + CoreMngt.CoreInstance.Coins;
        if (selectedIndex < 0)
        {
            describeText.text = "";
            priceText.text = "";
            return;
        }
        var entry = entries[selectedIndex];
        describeText.text = entry.item.description;
        priceText.text = CoreMngt.CoreInstance.GetPrice(entry.item).ToString();
        if (!CoreMngt.CoreInstance.CanAfford(entry.item)) notEnoughText.gameObject.SetActive(true);
    }

    public void BuyCurrent()
    {
        if (selectedIndex < 0) return;
         var k = CoreMngt.CoreInstance.TryBuy(entries[selectedIndex].item);
        RefreshInfo();
        if(k) buyCount++;
        
    }

    private void ShowPreview(int index)
    {
        for (int i = 0;i < entries.Length;i++)
        {
            if(entries[i].previewModel != null)
            {
                entries[i].previewModel.SetActive(i == index);
            }
        }
    }
}
