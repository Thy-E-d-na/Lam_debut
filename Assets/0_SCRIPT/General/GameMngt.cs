using System.Collections.Generic;
using UnityEngine;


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
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public List<IRoomController> rooms = new List<IRoomController>();
    public GameState currentState {  get; private set; } = GameState.Working;
    public void ChangeState(GameState next)
    {
        if(currentState == GameState.Ending || currentState == next) return;
        Debug.Log($"State: {currentState} -> {next}");
        currentState = next;
    }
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

        if (Input.GetKeyDown(KeyCode.Keypad1)) ChangeState(GameState.DaySummary);
        if (Input.GetKeyDown(KeyCode.Keypad2)) ChangeState(GameState.Shop);
        if (Input.GetKeyDown(KeyCode.Keypad3)) ChangeState(GameState.Bedroom);
        if (Input.GetKeyDown(KeyCode.Keypad4)) ChangeState(GameState.Working);

    }
    public void LeaveShop()
    {

    }
    public void Sleep()
    {

        CoreMngt.CoreInstance.FinishDayCount();
        CoreMngt.CoreInstance.ResetDailyVariable();
        if (!CoreMngt.CoreInstance.IsGameOver) return;
        foreach (var room in rooms)
        {
            room.ResetRoom();

        }
    }

    public void EndDay()
    {
        foreach (var room in rooms)
        {
            room.Freeze();

        }
        CoreMngt.CoreInstance.GetDailyWage();

    }


    void GameOverHandler(EndingType reason)
    {
        Debug.Log("Ending: " + reason);
        ChangeState(GameState.Ending);
    }
    void FinalEncounter()
    {
        Debug.Log("Final Encounter");
    }
}
