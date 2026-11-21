using UnityEngine;

public class TimeController : MonoBehaviour
{
 

    public float DayDuration => dayDuration;

    [SerializeField] private float dayDuration = 300f;
    public float TimeLeft { get; private set; }
    public bool isTimeOff => TimeLeft <= 0;
    private bool isPaused;

    private void Start()
    {
        TimeLeft = dayDuration;
        GameMngt.gmInstance.RegisterTimeControl(this);
    }
    private void Update()
    {
        if (isPaused) return;
        if (GameMngt.gmInstance.currentState != GameState.Working) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft < 0)
        {
            TimeLeft = 0;
            Debug.Log("Time up");
            GameMngt.gmInstance.EndDay();
        }
    }
    public void ResetTimer()
    {
        TimeLeft = dayDuration;
        isPaused = false;
    }
    public void SetPaused(bool paused)
    {
        isPaused = paused;
        Debug.Log("Day timer paused: " + paused);
    }
    private void OnDestroy()
    {
        GameMngt.gmInstance.UnregisterTimeControl(this);
    }
}
