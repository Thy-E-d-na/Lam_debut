using System.Collections.Generic;
using UnityEngine;

public class Basket : MonoBehaviour
{
    [SerializeField] private GateType gateType;
    [SerializeField] private int capacity;
    [SerializeField] private int tolerance = 3;
    private List<SortedSoul> sortedSouls = new List<SortedSoul>();
    private int currentLoad;

    public bool CanClear => currentLoad >= capacity;
    public bool IsOverflow => currentLoad > capacity + tolerance;

    public void Place(SortedSoul soul)
    {
        sortedSouls.Add(soul);
        currentLoad += soul.karma;
        Debug.Log($"{gateType} load {currentLoad}/{capacity} canClear={CanClear} overflow={IsOverflow}");
    }
    public SortedSoul TakeOut()
    {
        if(sortedSouls.Count == 0) 
        {
            Debug.Log($"{gateType} empty");
            return null;
        }
        else
        {
            var last = sortedSouls[sortedSouls.Count - 1];
            sortedSouls.RemoveAt(sortedSouls.Count - 1);
            currentLoad -= last.karma;
            Debug.Log($"{gateType} load {currentLoad}/{capacity} canClear={CanClear} overflow={IsOverflow}");
            return last;
        }

    }
}
