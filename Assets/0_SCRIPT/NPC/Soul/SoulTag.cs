using UnityEngine;


public enum SoulRank
{
    Good,
    Mid,
    Bad,
    Special
}

public class SortedSoul
{
    public SoulRank tag;
    public int karma;
    public SortedSoul(SoulRank rank, int kar)
    {
        this.tag = rank;
        this.karma = kar;
    }
}
public class SoulTag : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
