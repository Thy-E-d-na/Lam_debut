using System;
using UnityEngine;
using System.Collections;
public enum FinalPhase 
{ 
    Cutscene, 
    Escape, 
    Done 
}
public class FinalEncounterController : MonoBehaviour
{
    [SerializeField] float escapeDuration = 180f;
    [SerializeField] float timeLeft;
    [SerializeField] GameObject staff;
    [SerializeField] float staffDelay = 4f;
    [SerializeField] GameObject caughtPnl;
    [SerializeField] float caughtDelay = 2f;

    FinalPhase phase;
    FinMovement player;
    float staffTimer;
    public FinalPhase Phase => phase;
    public event Action<FinalPhase> OnPhaseChanged;

    void SetPhase(FinalPhase next)
    {
        phase = next;
        OnPhaseChanged?.Invoke(next);
    }
    public float TimeLeft => timeLeft;
    private void Start()
    {
        player = FindAnyObjectByType<FinMovement>();
        StartEscape();
    }
    void StartEscape()
    {
        timeLeft = escapeDuration;
        SetPhase(FinalPhase.Escape);
    }
    private void Update()
    {
        if (phase != FinalPhase.Escape) return;
        if (!staff.activeSelf && player.HasMoved) staffTimer += Time.deltaTime;
        if(staffTimer >= staffDelay) staff.SetActive(true);
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            Finish(false);
        }
    }
    void Finish(bool escaped)
    {
        SetPhase(FinalPhase.Done);
        if (escaped) CoreMngt.CoreInstance.TrueEnding();
        else CoreMngt.CoreInstance.CaughtByStaff();
    }
    public void ReachExit()
    {
        if (phase != FinalPhase.Escape) return;
        Finish(true);
    }
    public void Caught()
    {
        if (phase != FinalPhase.Escape) return;
        StartCoroutine(CaughtRoutine());
    }

    IEnumerator CaughtRoutine()
    {
        SetPhase(FinalPhase.Done);
        caughtPnl.SetActive(true);
        yield return new WaitForSeconds(caughtDelay);
        CoreMngt.CoreInstance.CaughtByStaff();
    }
}
