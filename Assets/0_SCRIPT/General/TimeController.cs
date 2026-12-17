using UnityEngine;

public class TimeController : MonoBehaviour
{

    [SerializeField] private float baseDuration = 860f;
    [SerializeField] private float durationStep = 140f;
    [SerializeField] private float minDuration = 300f;

    public float DayDuration
    {
        get
        {
            int day = CoreMngt.CoreInstance != null ? CoreMngt.CoreInstance.CurrentDay : 1;
            return Mathf.Max(minDuration, baseDuration - durationStep * (day - 1));
        }
    }
    public float TimeLeft { get; private set; }
    public bool isTimeOff => TimeLeft <= 0;

    private bool isPaused;        // set by Crisis through GameMngt.SetDayTimerPaused
    private bool dialoguePaused;

    private void Start()
    {
        TimeLeft = DayDuration;
        if (SaveMngt.SaveInstance != null)
        {
            float saved = SaveMngt.SaveInstance.TakePendingTimeLeft();
            if (saved > 0f) TimeLeft = saved;
        }

        GameMngt.gmInstance.RegisterTimeControl(this);
        if (DialogueMngt.DiaInstance != null)
            DialogueMngt.DiaInstance.OnDialogueChanged += HandleDialogueChanged;
    }
    private void Update()
    {
        if (GameMngt.gmInstance.currentState != GameState.Working) return;
        if (isPaused || dialoguePaused) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft < 0)
        {
            TimeLeft = 0;
            GameMngt.gmInstance.EndDay();
        }
    }
    public void ResetTimer()
    {
        TimeLeft = DayDuration;
        isPaused = false;
    }
    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }
    private void HandleDialogueChanged(bool inDialogue)
    {
        dialoguePaused = inDialogue;
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null)
            GameMngt.gmInstance.UnregisterTimeControl(this);
        if (DialogueMngt.DiaInstance != null)
            DialogueMngt.DiaInstance.OnDialogueChanged -= HandleDialogueChanged;
    }
}
