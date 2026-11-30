using UnityEngine;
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

    FinalPhase phase;
    public FinalPhase Phase => phase;
    public float TimeLeft => timeLeft;
    private void Start()
    {
        StartEscape();
    }
    void StartEscape()
    {
        timeLeft = escapeDuration;
        phase = FinalPhase.Escape;
        Debug.Log(phase);
    }
    private void Update()
    {
        if (phase != FinalPhase.Escape) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            Finish(false);
        }
    }
    void Finish(bool escaped)
    {
        phase = FinalPhase.Done;
        Debug.Log(phase);
        if (escaped) CoreMngt.CoreInstance.TrueEnding();
        else CoreMngt.CoreInstance.CaughtByStaff();
    }
    public void ReachExit()
    {
        if (phase != FinalPhase.Escape) return;
        Finish(true);
        Debug.Log(phase);
    }
}
