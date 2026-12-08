using System;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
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
    [SerializeField] private TMP_Text poorText;
    [SerializeField] private TMP_Text fullText;
    [SerializeField] private Camera previewCam;
    [SerializeField] private string fullMsg = "Inventory full.";
    [SerializeField] private string poorMsg = "Not enough coins.";
    private int selectedIndex = -1;
    private List<ShopItemButton> buttons = new List<ShopItemButton>();
    [SerializeField] private GameObject pnl;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private int minBuy = 1;
    [SerializeField] private int maxBuy = 5;

    [SerializeField] private SoundData buySound;
    [SerializeField] private SoundData failSound;
    [SerializeField] private SoundData selectSound;
   
    private int targetBuy;
    private int buyCount;
    private bool hasSpoken;
    private void Start()
    {
        pnl.SetActive(false);
        BuildList();
        targetBuy = UnityEngine.Random.Range(minBuy, maxBuy + 1);
        previewCam.enabled = false;
        CoreMngt.CoreInstance.OnInventoryChanged += RefreshInfo;
    }
    private void Update()
    {
        if(!pnl.activeSelf || entries.Length == 0) return;
        if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Select((selectedIndex - 1 + entries.Length) % entries.Length);
        }
        if(Input.GetKeyDown(KeyCode.DownArrow)|| Input.GetKeyDown(KeyCode.S))
        {
            Select((selectedIndex + 1) % entries.Length);
        }
        if(Input.GetKeyDown(KeyCode.Return)) BuyCurrent();
        if(Input.GetKeyDown(KeyCode.Escape)) Close();
    }
    public void Open()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (pnl.activeInHierarchy) return;
        pnl.SetActive(true);
        GameMngt.gmInstance.SetInteractMenuOpen(true);
        if (entries.Length > 0)
        {
            previewCam.enabled = true;
            Select(0,false);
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
    public void Select(int index, bool playSound = true)
    {
        // Only tick when the selection actually changes (not when re-clicking the same item).
        bool changed = index != selectedIndex;

        selectedIndex = index;
        ShowPreview(index);
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].SetSelected(i == index);
        }
        RefreshInfo();

        if (playSound && changed) SoundMngt.Play(selectSound);
    }
    private void RefreshInfo()
    {
        coinsText.text = CoreMngt.CoreInstance.Coins.ToString();
        if (selectedIndex < 0)
        {
            describeText.text = "";
            priceText.text = "";
            return;
        }
        if (!CoreMngt.CoreInstance.HasSpace)
        {
            fullText.text = fullMsg;
            fullText.gameObject.SetActive(true);
        }
        var entry = entries[selectedIndex];
        describeText.text = entry.item.description;
        priceText.text = CoreMngt.CoreInstance.GetPrice(entry.item).ToString();
        if (!CoreMngt.CoreInstance.CanAfford(entry.item))
        {

            poorText.gameObject.SetActive(true);
            poorText.text = poorMsg;
        }
    }

    public void BuyCurrent()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (selectedIndex < 0) return;
        var k = CoreMngt.CoreInstance.TryBuy(entries[selectedIndex].item);
        RefreshInfo();
        if (k)
        {
            buyCount++;
            SoundMngt.Play(buySound);
        }
        if(!k)
        {
            SoundMngt.Play(failSound);
        }
    }

    private void ShowPreview(int index)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].previewModel != null)
            {
                entries[i].previewModel.SetActive(i == index);
            }
        }
    }
    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
            CoreMngt.CoreInstance.OnInventoryChanged -= RefreshInfo;
    }
}
