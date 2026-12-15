
using System.Collections.Generic;
using UnityEngine;

public class SoulBag : MonoBehaviour
{
    public List<SoulData> souls = new List<SoulData>();
    public int Count => souls.Count;  
    public SoulData TakeNext()
    {
        if (souls.Count == 0) return null;
        var soul = souls[0];
        souls.RemoveAt(0);
        return soul;
    }
    public void ReturnBag(SoulData soul)
    {       
        souls.Add(soul);
    }
    public void ClearBag()
    {
        foreach (var soul in souls)
        {
            if (soul != null) Destroy(soul.gameObject);
        }
        souls.Clear();
    }
    public void ExportTo(List<SavedSoul> list)
    {
        foreach (SoulData soul in souls)
        {
            if (soul != null) list.Add(SavedSoul.From(soul));
        }
    }
}
