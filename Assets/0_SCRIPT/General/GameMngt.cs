using System;
using System.Collections.Generic;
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
    public GameState currentState { get; private set; } = GameState.Working;
    public EndingType? PendingEnding { get; private set; }
    public void ClearPendingEnding() => PendingEnding = null;
    public bool IsChangingDay { get; private set; }

    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private string newGameSceneName = "Pledge";
    public void ChangeState(GameState next)
    {
        if (currentState == GameState.Ending || currentState == next) return;
        
        currentState = next;
        OnGameStateChanged?.Invoke(currentState);
    }

    public event Action<GameState> OnGameStateChanged;
    private void Start()
    {
        CoreMngt.CoreInstance.OnFinalEvent += FinalEncounter;
        CoreMngt.CoreInstance.OnGameOver += GameOverHandler;

    }
    private void Update()
    {
#if UNITY_EDITOR

        if (SceneManager.GetActiveScene().buildIndex != gameplaySceneIndex) return;

        CoreMngt core = CoreMngt.CoreInstance;
        if (Input.GetKeyDown(KeyCode.Keypad1)) EndDay();
        if (Input.GetKeyDown(KeyCode.Keypad2)) core.InteractionCount();
        if (Input.GetKeyDown(KeyCode.Keypad3)) core.SoulClassified();
        if (Input.GetKeyDown(KeyCode.Keypad4)) TestFinal();
        if (Input.GetKeyDown(KeyCode.Keypad5)) { core.Deadlock(); core.Deadlock(); core.Deadlock(); } // Deadlock game over, right away
        if (Input.GetKeyDown(KeyCode.Keypad6)) { core.DebugLastDay(); EndDay(); }     // press OK on the summary -> BadEnding
        if (Input.GetKeyDown(KeyCode.Keypad7)) { core.DebugOneFailLeft(); EndDay(); } // quota not met, press OK -> MissedQuota
        if (Input.GetKeyDown(KeyCode.Keypad8)) core.DebugNoRodNoCoin();

#endif
    }
#if UNITY_EDITOR
    // Test only: jump straight to 3 conversations and start the Final flow.
    private void TestFinal()
    {
        CoreMngt core = CoreMngt.CoreInstance;
        if (currentState != GameState.Working || core.IsGameOver) return;
        while (!core.FinalPending) core.InteractionCount();
        core.TryTriggerFinalEvent();
    }
#endif
    private void OnDestroy()
    {
        if (gmInstance != this || CoreMngt.CoreInstance == null) return;
        CoreMngt.CoreInstance.OnFinalEvent -= FinalEncounter;
        CoreMngt.CoreInstance.OnGameOver -= GameOverHandler;
    }


    public void StartNewGame()
    {
        IsPaused = false;
        IsChangingDay = false;
        CoreMngt.CoreInstance.ResetGame();
        PendingEnding = null;
        currentState = GameState.Working;
        IsInteractMenuOpen = false;
        if (SaveMngt.SaveInstance != null)
        {
            SaveMngt.SaveInstance.ClearPending();
            SaveMngt.SaveInstance.SaveProgress();
        }
        SceneManager.LoadScene(newGameSceneName);
    }

    [SerializeField] private int gameplaySceneIndex = 2;

    [ContextMenu("Continue Game")]
    public void ContinueGame()
    {
        if (SaveMngt.SaveInstance == null || !SaveMngt.SaveInstance.HasRun) return;

        SetPaused(false);
        IsChangingDay = false;
        SaveMngt.SaveInstance.LoadProgress();
        PendingEnding = null;
        IsInteractMenuOpen = false;

        GameState saved = SaveMngt.SaveInstance.SavedState;
        if (saved == GameState.FinalEncounter)
        {
            currentState = GameState.FinalEncounter;
            SceneManager.LoadScene(finalSceneName);
            return;
        }

        currentState = saved == GameState.Bedroom ? GameState.Bedroom : GameState.Working;
        SceneManager.LoadScene(gameplaySceneIndex);
    }

    public void RegisterRoom(IRoomController room)
    {
        if (!rooms.Contains(room)) rooms.Add(room);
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
    public bool Sleep()
    {
        if (currentState != GameState.Bedroom) return false;

        CoreMngt.CoreInstance.NextDay();
        CoreMngt.CoreInstance.ResetDailyVariable();
        if (CoreMngt.CoreInstance.IsGameOver) return false;

        foreach (var room in rooms) room.ResetRoom();
        if (timeControl != null) timeControl.ResetTimer();
        IsChangingDay = true;
        return true;
    }

    public void BeginDay()
    {
        if (currentState != GameState.Bedroom) return;
        IsChangingDay = false;
        ChangeState(GameState.Working);
        if (SaveMngt.SaveInstance != null) SaveMngt.SaveInstance.SaveProgress();
    }

    #endregion




    void GameOverHandler(EndingType reason)
    {
        bool inFinal = currentState == GameState.FinalEncounter; // must be read before ChangeState(Ending)

        PendingEnding = reason;
        ChangeState(GameState.Ending);

        if (SaveMngt.SaveInstance != null)
        {
            if (inFinal) SaveMngt.SaveInstance.RecordEnding(reason); // keep the run: Load Game restarts Final
            else SaveMngt.SaveInstance.EndRun(reason);               // Gameplay endings wipe the run
        }

        bool hasCutscene = reason == EndingType.NoFishingRod
                        || reason == EndingType.Deadlock
                        || reason == EndingType.MissedQuota;
        if (hasCutscene) PlayCutscene(new[] { gameOverJudgement, gameOverCutscene }, menuSceneName);
        else SceneManager.LoadScene(menuSceneName);
    }


    #region[-----------Interact Menu----------] 

    public bool IsInteractMenuOpen { get; private set; }
    public event Action<bool> OnInteractMenuChanged;
    public void SetInteractMenuOpen(bool open)
    {
        if (open == IsInteractMenuOpen) return;

        IsInteractMenuOpen = open;
        OnInteractMenuChanged?.Invoke(open);

    }

    #endregion


    #region [-----------Time Control & Paused ----------] 

    private TimeController timeControl;
    public float DayTimeLeft => timeControl != null ? timeControl.TimeLeft : 0f;
    public bool IsPaused { get; private set; }
    public event Action<bool> OnPauseChanged;
    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        OnPauseChanged?.Invoke(paused);
    }
    public void RegisterTimeControl(TimeController t)
    {
        timeControl = t;
    }
    public void UnregisterTimeControl(TimeController t)
    {
        if (timeControl == t) timeControl = null;
    }
    public void SetDayTimerPaused(bool paused)
    {
        if (timeControl != null) timeControl.SetPaused(paused);
    }
    #endregion

    #region[-----------Final Encounter----------] 

    [SerializeField] private string finalSceneName = "FinalEncounter";
    void FinalEncounter()
    {
        if (currentState != GameState.Working) return;
        ChangeState(GameState.FinalEncounter);
        if (SaveMngt.SaveInstance != null) SaveMngt.SaveInstance.SaveProgress();
        PlayCutscene(new[] { finalCutsceneA, finalCutsceneB }, finalSceneName);
    }
    [Header("Cutscenes")]
    [SerializeField] private string cutsceneSceneName = "Cutscene";
    [SerializeField] private string finalCutsceneA = "Judgement";
    [SerializeField] private string gameOverJudgement = "Judgement_GO";
    [SerializeField] private string finalCutsceneB = "Execution";
    [SerializeField] private string gameOverCutscene = "GameOver";

    public string[] PendingCutscenes { get; private set; }
    public string AfterCutsceneScene { get; private set; }

    // Loads the Cutscene scene, which plays these states then loads nextScene.
    public void PlayCutscene(string[] states, string nextScene)
    {
        if (IsPaused) SetPaused(false);
        PendingCutscenes = states;
        AfterCutsceneScene = nextScene;
        SceneManager.LoadScene(cutsceneSceneName);
    }

    // Called by the Cutscene scene when it ends or is skipped.
    public void FinishCutscene()
    {
        string next = AfterCutsceneScene;
        PendingCutscenes = null;
        AfterCutsceneScene = null;
        SceneManager.LoadScene(next);
    }

    #endregion
}
