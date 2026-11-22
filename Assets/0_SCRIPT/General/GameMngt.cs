using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum GameState
{
    Working,
    DaySummary,
    Shop,
    Bedroom,
    FinalEncounter,
    Ending
}

public class GameMngt : MonoBehaviour
{
    public static GameMngt gmInstance;
    private void Awake()
    {
        if (gmInstance == null)
        {
            gmInstance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private List<IRoomController> rooms = new List<IRoomController>();
    public GameState currentState {  get; private set; } = GameState.Working;
    public EndingType? PendingEnding { get; private set; }
    public void ClearPendingEnding() => PendingEnding = null;

    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private string newGameSceneName = "Pledge";
    public void ChangeState(GameState next)
    {
        if(currentState == GameState.Ending || currentState == next) return;
        Debug.Log($"State: {currentState} -> {next}");
        currentState = next;
        OnGameStateChanged?.Invoke(currentState);
    }

    public event Action<GameState> OnGameStateChanged;
    private void Start()
    {
        CoreMngt.CoreInstance.OnFinalEvent += FinalEncounter;
        CoreMngt.CoreInstance.OnGameOver += GameOverHandler;

    }

    private void OnDestroy()
    {
        CoreMngt.CoreInstance.OnFinalEvent -= FinalEncounter;
        CoreMngt.CoreInstance.OnGameOver -= GameOverHandler;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) Sleep();
        if (Input.GetKeyDown(KeyCode.Keypad1)) EndDay();
        if (Input.GetKeyDown(KeyCode.Keypad2)) ConfirmSummary();
        if (Input.GetKeyDown(KeyCode.Keypad3)) LeaveShop();
        if (Input.GetKeyDown(KeyCode.Keypad4))
        {
            CoreMngt.CoreInstance.SoulClassified();
            Debug.Log($"Souls Sorted: {CoreMngt.CoreInstance.SoulsClassified}");
        }
    }

    public void StartNewGame()
    {
        CoreMngt.CoreInstance.ResetGame();
        PendingEnding = null;
        currentState = GameState.Working;
        SceneManager.LoadScene(newGameSceneName);
    }
    public void RegisterRoom(IRoomController room)
    {
        rooms.Add(room);
    }

    public void UnregisterRoom(IRoomController room)
    {
        rooms.Remove(room);
    }


    #region [-----------Daily progress----------]
    public void EndDay()
    {
        if (currentState != GameState.Working) return;
        foreach (var room in rooms)
        {
            room.Freeze();

        }
        if (CoreMngt.CoreInstance.IsGameOver) return;
        CoreMngt.CoreInstance.GetDailyWage();
        CoreMngt.CoreInstance.EvaluateQuota();
        ChangeState(GameState.DaySummary);
    }
    public void ConfirmSummary()
    {
        if (currentState != GameState.DaySummary) return;

        CoreMngt.CoreInstance.CheckQuotaEnding();
        if (CoreMngt.CoreInstance.IsGameOver) return;
        ChangeState(GameState.Shop);
    }

    public void LeaveShop()
    {
        if (currentState != GameState.Shop) return;
        ChangeState(GameState.Bedroom);
    }
    public void Sleep()
    {
        if (currentState != GameState.Bedroom) return;

        CoreMngt.CoreInstance.NextDay();
        CoreMngt.CoreInstance.ResetDailyVariable();
        if (CoreMngt.CoreInstance.IsGameOver) return;

        foreach (var room in rooms)
        {
            room.ResetRoom();
        }
        if (timeControl != null) timeControl.ResetTimer();
        ChangeState(GameState.Working);
    }

    #endregion




    void GameOverHandler(EndingType reason)
    {
        PendingEnding = reason;
        ChangeState(GameState.Ending);
        SceneManager.LoadScene(menuSceneName);
    }
    void FinalEncounter()
    {
        Debug.Log("Final Encounter");
    }


    #region [-----------Time Control & Paused ----------] 
    private TimeController timeControl;
    public bool IsPaused { get; private set; }
    public event Action<bool> OnPauseChanged;
    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        OnPauseChanged?.Invoke(paused);
    }
    public void RegisterTimeControl(TimeController t)
    {
        timeControl = t;
    }
    public void UnregisterTimeControl(TimeController t)
    {
        if(timeControl == t) timeControl = null;
    }
    public void SetDayTimerPaused(bool paused)
    {
        if (timeControl != null) timeControl.SetPaused(paused);
        Debug.Log($"SetDayTimerPaused: {paused}");
    }
    #endregion
}
