using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public enum GateType
{
    Bad,
    Mid,
    Good,
}
public class Gate : MonoBehaviour
{
    [SerializeField] private Slider currentLoadSlider;
    [SerializeField] private TMP_Text currentLoadText;
    [SerializeField] private GateType gateType;
    [SerializeField] private int capacity;
    [SerializeField] private int tolerance = 3;
    private List<SoulData> sortedSouls = new List<SoulData>();
    private int currentLoad;

    public bool CanClear => currentLoad >= capacity;
    public bool IsOverflow => currentLoad > capacity + tolerance;
    private void Start()
    {
        currentLoadSlider.maxValue = capacity;
    }
    public void Place(SoulData soul)
    {
        if (sortedSouls.Contains(soul)) return;
        sortedSouls.Add(soul);
        currentLoad += soul.Karma;
        currentLoadSlider.value = currentLoad;
        currentLoadText.text = $"{currentLoad}";
    }
    public void TakeOut()
    {
        if (sortedSouls.Count == 0) return;
        else
        {
            var last = sortedSouls[sortedSouls.Count - 1];
            sortedSouls.RemoveAt(sortedSouls.Count - 1);
            currentLoad -= last.Karma;
            currentLoadSlider.value = currentLoad;
            currentLoadText.text = $"{currentLoad}";
        }

    }
}
