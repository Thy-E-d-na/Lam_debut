using System;
using TMPro;
using UnityEngine;

public class ChatBubble : MonoBehaviour
{
    public enum CharAvt
    {
        Player,
        Soul,
        Staff,
        Boss,
    }

    [SerializeField] private Sprite playerImg;
    [SerializeField] private Sprite soulImg;
    [SerializeField] private Sprite staffImg;
    [SerializeField] private Sprite bossImg;

    private SpriteRenderer bg;
    private SpriteRenderer avt;
    private TextMeshPro text;
    private void Awake()
    {
        bg = transform.Find("Bg").GetComponent<SpriteRenderer>();
        avt = transform.Find("Avt").GetComponent<SpriteRenderer>();
        text = transform.Find("Text").GetComponent<TextMeshPro>();
    }
    private void Start()
    {
        Setup(CharAvt.Player,"xbciiwhakfhbenbzyghaahjsgdfhajwvmxbciiwhakfhbenbzygha");
    }

    private void Setup(CharAvt img, string t)
    {
        text.SetText(t);
        text.ForceMeshUpdate();
        Vector2 textSz = text.GetRenderedValues(false);
        Vector2 padding = new Vector2(7f,2f);
        bg.size = textSz + padding;
        Vector2 offset = new Vector2(-2f, 0f);
        avt.sprite = GetAvtImg(img);
    }
    private Sprite GetAvtImg(CharAvt img)
    {
        switch(img)
        {
            default:
            case CharAvt.Player: return playerImg;
                
            case CharAvt.Soul: return soulImg;
                
            case CharAvt.Staff: return staffImg;
                
            case CharAvt.Boss: return bossImg;
                
        }
        return Resources.Load<Sprite>($"ChatBubble/Avt/{img}");
    }


}
