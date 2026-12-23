using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections;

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
    [SerializeField] private float clearDelay = 3f;
    [SerializeField] private ParticleSystem magCir;
    [SerializeField] private ParticleSystem soulRise;
    [SerializeField] private GameObject overflowNotice;
    private List<SoulData> sortedSouls = new List<SoulData>();
    private int currentLoad;

    private bool isClearing;
    public bool CanClear => currentLoad >= capacity;
    public bool IsOverflow => currentLoad > capacity + tolerance;

    public event Action<GateType, List<SortedSoul>, bool> OnCleared;
    public event Action<GateType> OnSoulPlaced;
    public event Action<GateType> OnClearStarted;
    public bool Has(SoulData soul) => sortedSouls.Contains(soul);
    private void Awake()
    {
        currentLoadSlider.maxValue = capacity;
        UpdateLoadUI();
    }

    // The only place that writes the load board: slider + "current/capacity".
    private void UpdateLoadUI()
    {
        currentLoadSlider.value = currentLoad;
        currentLoadText.text = $"{currentLoad}/{capacity}";
        if (overflowNotice != null) overflowNotice.SetActive(IsOverflow);
    }

    public void Place(SoulData soul)
    {
        if (sortedSouls.Contains(soul)) return;
        sortedSouls.Add(soul);
        currentLoad += soul.Karma;
        UpdateLoadUI();
        OnSoulPlaced?.Invoke(gateType);
        if (CanClear && !isClearing) StartCoroutine(ClearAfterDelay());
    }

    IEnumerator ClearAfterDelay()
    {
        OnClearStarted?.Invoke(gateType);
        isClearing = true;
        magCir.gameObject.SetActive(true);
        magCir.Play();
        yield return new WaitForSeconds(clearDelay);

        soulRise.gameObject.SetActive(true);
        soulRise.Emit(sortedSouls.Count);
        bool overflow = IsOverflow;
        List<SortedSoul> sentSoul = new List<SortedSoul>();
        foreach (var s in sortedSouls)
        {
            sentSoul.Add(s.Data);
            Destroy(s.gameObject);
        }
        sortedSouls.Clear();
        currentLoad = 0;
        UpdateLoadUI();

        OnCleared?.Invoke(gateType, sentSoul, overflow);
        isClearing = false;

        magCir.Stop();
        magCir.gameObject.SetActive(false);
        soulRise.gameObject.SetActive(false);
    }

    public void TakeOut()
    {
        if (sortedSouls.Count == 0) return;
        var last = sortedSouls[sortedSouls.Count - 1];
        sortedSouls.RemoveAt(sortedSouls.Count - 1);
        currentLoad -= last.Karma;
        UpdateLoadUI();
    }

    // End of the work day: empty the basket without scoring it.
    public void ResetGate()
    {
        StopAllCoroutines();
        isClearing = false;
        foreach (var s in sortedSouls)
        {
            if (s != null) Destroy(s.gameObject);
        }
        sortedSouls.Clear();
        currentLoad = 0;
        UpdateLoadUI();

        magCir.Stop();
        magCir.gameObject.SetActive(false);
        soulRise.gameObject.SetActive(false);
    }

    public void RestoreSoul(SoulData soul)
    {
        sortedSouls.Add(soul);
        currentLoad += soul.Karma;
        UpdateLoadUI();
        if (CanClear && !isClearing) StartCoroutine(ClearAfterDelay());
    }

    public void ExportTo(List<SavedSoul> list, int gateIndex)
    {
        foreach (SoulData soul in sortedSouls)
        {
            if (soul == null) continue;

            SavedSoul s = SavedSoul.From(soul);
            s.gate = gateIndex;
            list.Add(s);
        }
    }
}