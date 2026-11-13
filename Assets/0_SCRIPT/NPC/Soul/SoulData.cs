using UnityEngine;

public class SoulData : MonoBehaviour
{
    public SortedSoul Data { get; private set; }
    public bool IsWeighed => Data != null;
    public void SetData(SortedSoul data)
    {
        if (Data == null)
        {
            Data = data;
        }
    }
}
public enum SoulTag
{
    Good,
    Mid,
    Bad,
    Special
}

public class SortedSoul
{
    public SoulTag tag;
    public int karma;
    public SortedSoul(SoulTag rank, int kar)
    {
        this.tag = rank;
        this.karma = kar;
    }
}