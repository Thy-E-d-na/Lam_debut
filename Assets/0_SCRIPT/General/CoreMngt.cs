using System;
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
    MissedQuota,
    Drowned,
    Burned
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
            ResetInventory();
        }
        else
        {
            Destroy(gameObject);
        }
    }


    #region ===================== PROGRESS  =====================
    [Header("Progress variables")]
    [SerializeField] private int coins;
    [SerializeField] private int curentDay = 1;
    [SerializeField] private int startRods = 2;
    [SerializeField] private int fishingRodPrice = 11; // rise price after each purchase


    [SerializeField] private int limitDay = 7;
    [SerializeField] private int minRod = 0;
    [SerializeField] private int baseQuota = 3;
    [SerializeField] private int quotaStep = 1;
    [SerializeField] private int fishingRodPriceStep = 1;
    [SerializeField] private int failLimit = 3;
    [SerializeField] private int interactionCount = 0;
    [SerializeField] private int interactionLimit = 3;
    [SerializeField] private int inventoryCapacity = 6;
    [SerializeField] private int soulPrice = 10;
    [SerializeField] private int soulPriceStep = 1;
    [SerializeField] private int minSoulPrice = 5;

    [SerializeField] private ItemData rodItem;
    [SerializeField] private ItemData[] allItems;
    private int passCount, failCount;
    private int daysWithoutFuel;
    private bool usedFuelToday;
    private bool isGameOver = false;
    private ItemData[] inventory;

    #endregion


    #region ===================== DAILY =====================
    private int soulCollected = 0; // R1
    private int soulsClassified = 0; //R3
    private int dailyCoin = 0;
    private int deadlockCount = 0; //R3
    private int dailyPenalty;
    private bool talkedToday;
    public int DailyQuota => baseQuota + quotaStep * (curentDay - 1);
    #endregion

    #region ===================== PUBLIC =====================
    public int SoulsClassified => soulsClassified;
    public int PassCount => passCount;
    public int FailCount => failCount;
    public int DailyCoin => dailyCoin;
    public bool HasRod => TotalRods > 0;
    public int Coins => coins;
    public int SoulClassified() => soulsClassified++;
    public int CurrentDay => curentDay;
    public int TotalRods => CountItem(rodItem) + (rodInHand ? 1 : 0);
    public bool TalkedToday => talkedToday;
    public bool FinalPending => interactionCount >= interactionLimit;
    public bool IsGameOver => isGameOver;
    public int InventorySize => inventory.Length;
    public bool HasSpace => TotalItems < inventoryCapacity;
    public ItemData GetSlot(int index) => inventory[index];
    public int SoulPrice => Mathf.Max(minSoulPrice, soulPrice - soulPriceStep * (curentDay - 1));

    #endregion

    #region ===================== EVENTS =====================

    public event Action OnFinalEvent; 
    public event Action NotEnoughCoins;
    public event Action<EndingType> OnGameOver;
    public event Action OnInventoryChanged;
    public event Action <bool> OnRodInHand;
    public event Action <int> OnSoulTalked;
    public event Action<ItemData> OnItemUsed;
    public event Action<ItemData> OnItemStored;
    #endregion

    #region ===================== GENERAL =====================
 
   
#if UNITY_EDITOR
    public void DebugLastDay() => curentDay = limitDay;
    public void DebugOneFailLeft() => failCount = failLimit - 1;
    public void DebugNoRodNoCoin()
    {
        for (int i = 0; i < inventory.Length; i++)
            if (inventory[i] == rodItem) inventory[i] = null;
        SetRodInHand(false);
        coins = 0;
        OnInventoryChanged?.Invoke();
    }
#endif

    #endregion
    public void SetRodInHand(bool value)
    {
        if(rodInHand == value) return;
        rodInHand = value;
        OnRodInHand?.Invoke(value);
    }


    public void BrokenRod()
    {
        if (!rodInHand) return;
        else
        {
            SetRodInHand(false);

        }
        OnInventoryChanged?.Invoke();
    }
    public void CollectSoul() => soulCollected++;

    public void InteractionCount()
    {
        if (isGameOver) return;
        talkedToday = true;
        interactionCount++;
        OnSoulTalked?.Invoke(interactionCount);
    }
    public void HazardDeath(EndingType reason)
    {
        if (reason != EndingType.Drowned && reason != EndingType.Burned) return; // hazard zones only
        if (isGameOver) return;
        EndGame();
        OnGameOver?.Invoke(reason);
    }

    #region ===================== DAILY CHECK =====================

    public void EvaluateQuota()
    {
        if (isGameOver) return;

        if (soulsClassified >= DailyQuota) passCount++;
        else failCount++;
    }
    public int GetDailyWage()
    {
        dailyCoin = soulPrice * (soulsClassified - deadlockCount);
        coins = Mathf.Max(0, coins + dailyCoin);
        return coins;
    }

    public void ResetDailyVariable()
    {
        if (isGameOver) return;
        ReturnRodToBag();
        soulCollected = 0;
        soulsClassified = 0;
        dailyCoin = 0;
        deadlockCount = 0;
        talkedToday = false;
        if (TotalRods <= minRod && coins <= fishingRodPrice)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.NoFishingRod);
        }
    }
    #endregion


    #region ===================== GENERAL =====================

  
    public void NextDay()
    {
        if (isGameOver) return;
        curentDay++;
        AdvanceFuelDay();
    }
    
    public void CheckQuotaEnding()
    {
        if (isGameOver) return;
        if (failCount >= failLimit)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.MissedQuota);
            return;
        }
        if (curentDay >= limitDay)
        {
            EndGame();
            OnGameOver?.Invoke(EndingType.BadEnding);
        }
    }

    public void EndGame() => isGameOver = true;
    public void CaughtByStaff()
    {
        if (isGameOver) return;
        EndGame();
        OnGameOver?.Invoke(EndingType.CaughtByStaff);
    }
    public void Deadlock()
    {
        if (isGameOver) return;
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
    public void TryTriggerFinalEvent()
    {
        if (isGameOver || interactionCount < interactionLimit) return;
        OnFinalEvent?.Invoke();
    }
    public void ResetGame()
    {
        isGameOver = false;
        coins = 0;
        curentDay = 1;
        ResetInventory();
        fishingRodPrice = 11;
        minRod = 0;
        interactionCount = 0;
        soulCollected = 0;
        soulsClassified = 0;
        dailyCoin = 0;
        deadlockCount = 0;
        daysWithoutFuel = 0;
        usedFuelToday = false;
        passCount = 0;
        failCount = 0;
        talkedToday = false;
    }

    #endregion


    #region [===================== PackData =====================]

    public void ExportState(SaveData data)
    {
        data._coins = coins;
        data._curentDay = curentDay;
        data._fishingRodPrice = fishingRodPrice;
        data._interactionCount = interactionCount;
        data._passCount = passCount;
        data._failCount = failCount;
        data._daysWithoutFuel = daysWithoutFuel;
        data._rodInHand = rodInHand;

        data._bagIds = new int[inventory.Length];
        for (int i = 0; i < inventory.Length; i++)
        {
            data._bagIds[i] = inventory[i] != null ? inventory[i].id : -1;
        }

        data._soulCollected = soulCollected;
        data._soulsClassified = soulsClassified;
        data._deadlockCount = deadlockCount;
        data._dailyCoin = dailyCoin;
        data._talkedToday = talkedToday;
        data._usedFuelToday = usedFuelToday;
        data._fuelBoostToday = fuelBoostToday;
    }

    public void ImportState(SaveData source)
    {
        if (source == null) return;
        ResetGame();

        coins = source._coins;
        curentDay = source._curentDay;
        fishingRodPrice = source._fishingRodPrice;
        interactionCount = source._interactionCount;
        passCount = source._passCount;
        failCount = source._failCount;
        daysWithoutFuel = source._daysWithoutFuel;
        soulCollected = source._soulCollected;
        soulsClassified = source._soulsClassified;
        deadlockCount = source._deadlockCount;
        dailyCoin = source._dailyCoin;
        talkedToday = source._talkedToday;
        usedFuelToday = source._usedFuelToday;
        fuelBoostToday = source._fuelBoostToday;
        for (int i = 0; i < inventory.Length && i < source._bagIds.Length; i++)
        {
            inventory[i] = FindItem(source._bagIds[i]);
        }
        SetRodInHand(source._rodInHand);
        OnInventoryChanged?.Invoke();
    }

    #endregion

    #region[===================== DIALOGUE =====================]
    public int Interactions => interactionCount;


    #endregion

    #region[===================== INVENTORY & SHOP =====================]


    private ItemData FindItem(int id)
    {
        foreach (ItemData item in allItems)
        {
            if (item != null && item.id == id) return item;
        }
        return null;
    }
    private bool rodInHand;
    public bool RodInHand => rodInHand;
    public int TotalItems
    {
        get
        {
            int total = 0;
            for (int i = 0; i < inventory.Length; i++)
            {
                if (inventory[i] != null) total++;
            }
            return total;
        }
    }

    public bool UseSlot(int index)
    {
        if (index < 0 || index >= inventory.Length) return false;
        ItemData item = inventory[index];
        if (item == null) return false;

        switch (item.type)
        {
            case ItemType.Fuel:
                if (!usedFuelToday) fuelBoostToday = UnityEngine.Random.Range(fuelBoostMin, fuelBoostMax);
                usedFuelToday = true;
                break;
            case ItemType.SpeedItem: break;
            case ItemType.FishingRod: 
                if(rodInHand) return false; 
                else SetRodInHand(true); 
                break;
            case ItemType.Bubble: break;
            default: return false; 
        }
        inventory[index] = null;        // take the item out of its slot
        OnInventoryChanged?.Invoke();   // hotbar redraws
        OnItemUsed?.Invoke(item);
        return true;

    }
    public bool RestoreRod(int index)
    {
        if (!rodInHand) return false;
        if (index < 0 || index >= inventory.Length) return false;
        if (inventory[index] != null) return false;

        inventory[index] = rodItem;
        SetRodInHand(false);
        OnInventoryChanged?.Invoke();
        OnItemStored?.Invoke(rodItem); // NEW
        return true;
    }
    public bool EquipRodFromBag()
    {
        if (rodInHand) return true;
        if (!RemoveItem(rodItem)) return false;
        else
        {
            SetRodInHand(true);
            return true;
        }
    }
    private void ReturnRodToBag()
    {
        if(!rodInHand || !HasSpace) return;
        if (rodInHand && HasSpace)
        {
            SetRodInHand(false);
            AddItem(rodItem);
        }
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

        if (item == null || item.type == ItemType.Decor || !HasSpace || !CanAfford(item)) return false;
        var price = GetPrice(item);
        if (coins < price) return false;
        else coins -= price;
        AddItem(item);
        if (item.type == ItemType.FishingRod) fishingRodPrice += fishingRodPriceStep;

        return true;
    }
    public int CountItem(ItemData item)
    {
        int count = 0;
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] == item) count++;
        }
        return count;
    }
    public void AddItem(ItemData item, int amount = 1)
    {
        int added = 0;

        for (int i = 0; i < inventory.Length && added < amount; i++)
        {
            if (inventory[i] == null)
            {
                inventory[i] = item;
                added++;
            }
        }
        if (added > 0)
        {
            OnInventoryChanged?.Invoke();
            OnItemStored?.Invoke(item); 
        }

    }
    public bool RemoveItem(ItemData item, int amount = 1)
    {
        if (CountItem(item) < amount) return false;
        int removed = 0;
        for (int i = 0; i < inventory.Length && removed < amount; i++)
        {
            if (inventory[i] == item)
            {
                inventory[i] = null;
                removed++;
            }
        }
        OnInventoryChanged?.Invoke();
        return true;
    }

    private void ResetInventory()
    {
        inventory = new ItemData[inventoryCapacity];
        AddItem(rodItem, startRods);
        SetRodInHand(false);
    }

    #endregion


    #region [===================== Item boost =====================]
    [SerializeField] private float fuelBoostMin = 0.05f;
    [SerializeField] private float fuelBoostMax = 0.1f;
    [SerializeField] private float fuelDebuffDay1 = 0.4f;
    [SerializeField] private float fuelDebuffDay2 = 0.8f;
    private float fuelBoostToday;
    public float FuelMultiplier
    {
        get
        {
            if(usedFuelToday) return 1f + fuelBoostToday;
            else if (daysWithoutFuel == 1) return 1f - fuelDebuffDay1;
            else if (daysWithoutFuel == 2) return 1f - fuelDebuffDay2;
            else return 1f;
        }
    }
    public int DebuffLevel
    {
        get
        {
            if (usedFuelToday) return 0;
            else if (daysWithoutFuel == 1) return 1;
            else if (daysWithoutFuel == 2) return 2;
            else return 0;
        }
    }
    private void AdvanceFuelDay()
    {
        if(usedFuelToday)
        {
            daysWithoutFuel = 0;
        }
        else daysWithoutFuel++;
        usedFuelToday = false;
    }
    #endregion
}

