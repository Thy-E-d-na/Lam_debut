using System;
using System.Collections.Generic;
using UnityEngine;

public enum SoulType
{
    Good,
    Neutral,
    Bad,
}
public enum EndingType
{
    BadEnding,
    TrueEnding,
    NoFishingRod,
    Deadlock,
    CaughtByStaff,
    MissedQuota
}
[Serializable]
public class Item
{
    public int id;
    public string name;
    public Item(int i)
    {
        this.id = i;
    }
}
public class CoreMngt : MonoBehaviour
{
    public static CoreMngt CoreInstance { get; private set; }
    private void Awake()
    {
        if (CoreInstance == null)
        {
            CoreInstance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #region ===================== PROGRESS  =====================
    [Header("Progress variables")]
    [SerializeField] private int coins;
    [SerializeField] private int cureentDay = 1;
    [SerializeField] private int fishingRod = 2;
    [SerializeField] private int fishingRodPrice = 11; // rise price after each purchase

    
    [SerializeField] private int limitDay = 7;
    [SerializeField] private int minRod = 0;
    [SerializeField] private int baseQuota = 3;
    [SerializeField] private int quotaStep = 1;
    [SerializeField] private int fishingRodPriceStep = 1;
    [SerializeField] private int failLimit = 3;
    [SerializeField] private int interactionCount = 0;
    [SerializeField] private int interactionLimit = 3;

    private int passCount, failCount;
    private int  speedItemCount, daysWithoutFuel;
    private bool usedFuelToday, usedSpeedItemToday;

    #endregion


    #region ===================== DAILY =====================
    private int soulCollected = 0; // R1
    private int soulsClassified = 0; //R3
    private int dailyCoin = 0;
    private int deadlockCount = 0; //R3
    private int dailyPenalty;
    public int DailyQuota => baseQuota + quotaStep * (cureentDay - 1);
    #endregion

    #region ===================== PUBLIC =====================
    public int SoulsClassified => soulsClassified;
    public int PassCount => passCount;
    public int FailCount => failCount;
    public int DailyCoin => dailyCoin;
    public int fuelCount;
    public int Coins => coins;

    #endregion
    
    

    #region ===================== EVENTS =====================


    public event Action OnFinalEvent; // interactionCount == 3
    public event Action NotEnoughCoins;
    public event Action<EndingType> OnGameOver;
    public event Action OnInventoryChanged;

    // all fishing rod destroyed & not enough money to buy new one b4 new day
    // deadlockCount >= 3 
    // being catched by the staff at final encounter
    #endregion

    #region ===================== GENERAL =====================
    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;
    [SerializeField] private int soulPrice = 10;

    [SerializeField] private List<Item> myItems = new List<Item>();
    #endregion
   
    public bool HasRod => fishingRod > 0;
    public void BrokenRod()
    {
        if (fishingRod <= 0) return;
        else fishingRod--;
        OnInventoryChanged?.Invoke();
    }
    public void CollectSoul() => soulCollected++;

    public void InteractionCount()
    {
        if (isGameOver) return;
        interactionCount++;
        if (interactionCount >= interactionLimit)
        {
            OnFinalEvent?.Invoke();
        }
    }

    // ===================== DAILY CHECK =====================

    //daily sum: calculate coins > shop > finish day > reset daily variable

    public void EvaluateQuota()
    {
        if(isGameOver) return;
        if (soulsClassified >= DailyQuota) passCount++;
        else failCount++;
        Debug.Log($"Day {cureentDay}: {soulsClassified}/{DailyQuota} | pass {passCount} fail {failCount}");
    }
    public int GetDailyWage()
    {
        dailyCoin = soulPrice * (soulsClassified - deadlockCount);
        coins = Mathf.Max(0, coins + dailyCoin);
        return coins;
    }

    public int SoulClassified() => soulsClassified++;
    public void ResetDailyVariable()
    {
        if (isGameOver) return;
        soulCollected = 0;
        soulsClassified = 0;
        dailyCoin = 0;
        deadlockCount = 0;
        if (fishingRod <= minRod && coins <= fishingRodPrice)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.NoFishingRod);
        }
    }
    public void ResetGame()
    {
        isGameOver = false;
        coins = 0;
        cureentDay = 1;
        fishingRod = 2;
        fishingRodPrice = 11;
        minRod = 0;
        interactionCount = 0;
        soulCollected = 0;
        soulsClassified = 0;
        dailyCoin = 0;
        deadlockCount = 0;
        fuelCount = 0;
        speedItemCount = 0;
        daysWithoutFuel= 0;
        usedFuelToday = false;
        usedSpeedItemToday = false;
        passCount = 0; 
        failCount = 0;
    }
    // ===================== GENERAL =====================


    public void Deadlock()
    {
        deadlockCount++;
        if (deadlockCount >= 3)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.Deadlock);
        }
    }
    public void TrueEnding()
    {
        if (isGameOver) return;
        EndGame();
        OnGameOver?.Invoke(EndingType.TrueEnding);
    }
    public void CaughtByStaff()
    {
        if (isGameOver) return;
        EndGame();
        OnGameOver?.Invoke(EndingType.CaughtByStaff);
    }
    public void NextDay()
    {
        if (isGameOver) return;
        cureentDay++;
    }
    public void EndGame() => isGameOver = true;
    public void CheckQuotaEnding()
    {
        if (isGameOver) return;
        if (failCount >= failLimit)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.MissedQuota);
            return;
        }
        if(cureentDay >= limitDay)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.BadEnding);
        }
    }
    #region PackData

    public void ExportState(SaveData data)
    {
       data._coins = coins;
       data._curentDay = cureentDay;
       data._fishingRod = fishingRod;
       data._fishingRodPrice = fishingRodPrice;
       data._interactionCount = interactionCount;
    }

    public void ImportState(SaveData source)
    {
        if(source == null) return;
       coins = source._coins;
       cureentDay = source._curentDay;
       fishingRod = source._fishingRod;
       fishingRodPrice = source._fishingRodPrice;
       interactionCount = source._interactionCount;


       ResetDailyVariable();
    }
    #endregion

    #region[===================== INVENTORY & SHOP =====================]

    [SerializeField] private ItemData testItem;
    [ContextMenu("Test Buy")]
    private void TestBuy()
    {
        TryBuy(testItem);
    }

    public int GetPrice(ItemData item)
    {
        if (item.type == ItemType.FishingRod) return fishingRodPrice;
        else return item.price;
    
    }
    public bool CanAfford(ItemData item)
    {
        return coins >= GetPrice(item);
    }
    public bool TryBuy(ItemData item)
    {
        if(item == null) return false;
        var price = GetPrice(item);
        if(coins < price) return false;
        else coins -= price;
        switch(item.type)
        {
            case ItemType.FishingRod: fishingRod++; fishingRodPrice += fishingRodPriceStep; break;
            case ItemType.Fuel: fuelCount++; break;
        }
        OnInventoryChanged?.Invoke();
        return true;
    }

    #endregion
}

#region 

#endregion
