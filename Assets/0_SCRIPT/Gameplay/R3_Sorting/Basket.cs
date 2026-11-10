using System.Collections.Generic;
using UnityEngine;

public class Basket : MonoBehaviour
{
    [SerializeField] private GateType gateType;
    [SerializeField] private int capacity;
    [SerializeField] private int tolerance = 3;
    private List<SortedSoul> sortedSouls = new List<SortedSoul>();
    private int currentLoad;

    public bool CanClear => currentLoad >= capacity - tolerance;
    public bool IsOverflow => currentLoad > capacity + tolerance;

    public void Place(SortedSoul soul)
    {
        sortedSouls.Add(soul);
        currentLoad += soul.karma;
        Debug.Log($"{gateType} load {currentLoad}/{capacity} canClear={CanClear} overflow={IsOverflow}");
    }
}
