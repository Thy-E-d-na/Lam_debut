using System.Collections.Generic;
using UnityEngine;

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
    private void Start()
    {
        CoreMngt.CoreInstance.BadEnd += BadEndTrigger; //good staff
        CoreMngt.CoreInstance.OnFinalEvent += FinalEncounter;
        CoreMngt.CoreInstance.TrueEnd += TrueEndTrigger;
        CoreMngt.CoreInstance.OnGameOver += GameOverHandler;


        
    }

    private void OnDestroy()
    {
        CoreMngt.CoreInstance.BadEnd -= BadEndTrigger;
        CoreMngt.CoreInstance.OnFinalEvent -= FinalEncounter;
        CoreMngt.CoreInstance.OnGameOver -= GameOverHandler;
        CoreMngt.CoreInstance.TrueEnd -= TrueEndTrigger;
    }
    private void Update()
    {
        
    }
  
    public void CloseShop()
    {

        foreach (var room in rooms)
        {
            room.ResetRoom();

        }
        CoreMngt.CoreInstance.FinishDayCount();
        CoreMngt.CoreInstance.ResetDailyVariable();
    }
    public void EndDay()
    {
        foreach (var room in rooms)
        {
            room.Freeze();

        }
        CoreMngt.CoreInstance.GetDailyWage();

    }

    void BadEndTrigger()
    {
        Debug.Log("Game Over");
    }
    void TrueEndTrigger()
    {
        Debug.Log("Good End");
    }
    void GameOverHandler(EndingType reason)
    {

    }
    void FinalEncounter()
    {
        Debug.Log("Final Encounter");
    }
}
