using UnityEngine;
using System.Collections.Generic;
using System;
using System.IO;

[Serializable]
public class SaveData
{
    #region PERMANENT
    public List<EndingType> endingsAchieved = new List<EndingType>();
    #endregion

    #region RUN
    public bool _hasRun;
    public int _coins;
    public int _curentDay;
    public int _fishingRodPrice;
    public int _interactionCount;
    public int _passCount;
    public int _failCount;
    public int _daysWithoutFuel;
    public bool _rodInHand;
    public int[] _bagIds = new int[6];
    #endregion

    #region DAY
    public int _soulCollected;
    public int _soulsClassified;
    public int _deadlockCount;
    public int _dailyCoin;
    public bool _talkedToday;
    public bool _usedFuelToday;
    public float _fuelBoostToday;
    public float _timeLeft;
    public GameState _state;

    public bool _hasPosition;
    public Vector3 _playerPos;
    public Quaternion _playerRot;

    public List<SavedSoul> _bagSouls = new List<SavedSoul>();
    public List<SavedSoul> _gateSouls = new List<SavedSoul>();

    public float _drinkBonus;
    public float _drinkTimeLeft;
    #endregion
}

[Serializable]
public class SavedSoul
{
    public Vector3 pos;
    public bool weighed;
    public SoulTag tag;
    public int karma;
    public int gate;

    public static SavedSoul From(SoulData soul)
    {
        SavedSoul s = new SavedSoul();
        s.pos = soul.transform.position;
        s.weighed = soul.IsWeighed;
        if (soul.IsWeighed)
        {
            s.tag = soul.Data.tag;
            s.karma = soul.Data.karma;
        }
        return s;
    }
}

public class SaveMngt : MonoBehaviour
{
    public static SaveMngt SaveInstance;
    private SaveData data;
    private string SavePath => Path.Combine(Application.persistentDataPath, "savedata.json");
    public bool HasRun => data != null && data._hasRun;
    public GameState SavedState => data._state;
    private float pendingTimeLeft;

    private Transform player;
    private bool hasPendingPosition;
    private Vector3 pendingPosition;
    private Quaternion pendingRotation;
    public void RegisterPlayer(Transform t) => player = t;

    private List<SavedSoul> pendingSouls = new List<SavedSoul>();
    private List<SavedSoul> pendingGateSouls = new List<SavedSoul>();

    private bool hasPendingDrink;
    private float pendingDrinkBonus;
    private float pendingDrinkTime;

    void Awake()
    {
        if (SaveInstance != null && SaveInstance != this)
        {
            Destroy(gameObject);
            return;
        }
        SaveInstance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        LoadFromDisk();

    }

    private void WriteToDisk()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError("SaveMngt: cannot write save file. " + e.Message);
        }
    }
    private void LoadFromDisk()
    {
        if (!File.Exists(SavePath))
        {
            data = new SaveData();
            return;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) data = new SaveData();
        }
        catch (Exception e)
        {
            Debug.LogWarning("SaveMngt: cannot read save file. " + e.Message);
            data = new SaveData();
        }
    }

    [ContextMenu("Save Now")]
    public void SaveProgress()
    {
        if (CoreMngt.CoreInstance == null) return;

        CoreMngt.CoreInstance.ExportState(data);
        if (GameMngt.gmInstance != null)
        {
            data._timeLeft = GameMngt.gmInstance.DayTimeLeft;
            data._state = GameMngt.gmInstance.currentState;
        }

        data._hasPosition = false;
        data._bagSouls.Clear();
        data._gateSouls.Clear();
        data._drinkBonus = 0f;
        data._drinkTimeLeft = 0f;
        if (data._state != GameState.FinalEncounter) ExportGameplayScene();

        data._hasRun = true;
        WriteToDisk();
    }

    private void ExportGameplayScene()
    {
        if (player != null)
        {
            data._hasPosition = true;
            data._playerPos = player.position;
            data._playerRot = player.rotation;
            if (player.TryGetComponent(out SoulBag bag)) bag.ExportTo(data._bagSouls);
            if (player.TryGetComponent(out SpeedModifier speed)) speed.ExportTo(data);
        }

        Room3Controller room3 = FindAnyObjectByType<Room3Controller>();
        if (room3 != null) room3.ExportGates(data._gateSouls);
    }

    [ContextMenu("Load Now")]
    public void LoadProgress()
    {
        if (CoreMngt.CoreInstance == null || !HasRun) return;

        CoreMngt.CoreInstance.ImportState(data);
        ClearPending();
        if (data._state == GameState.FinalEncounter) return;

        pendingTimeLeft = data._timeLeft;
        hasPendingPosition = data._hasPosition;
        pendingPosition = data._playerPos;
        pendingRotation = data._playerRot;
        pendingSouls = new List<SavedSoul>(data._bagSouls);
        pendingGateSouls = new List<SavedSoul>(data._gateSouls);
        hasPendingDrink = data._drinkTimeLeft > 0f;
        pendingDrinkBonus = data._drinkBonus;
        pendingDrinkTime = data._drinkTimeLeft;
    }

    [ContextMenu("Delete Save")]
    private void DeleteSave()
    {
        data = new SaveData();
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Debug.Log("SaveMngt: save deleted");
    }

    public void ClearPending()
    {
        pendingTimeLeft = 0f;
        hasPendingPosition = false;
        pendingSouls = new List<SavedSoul>();
        pendingGateSouls = new List<SavedSoul>();
        hasPendingDrink = false;
    }
    public float TakePendingTimeLeft()
    {
        float t = pendingTimeLeft;
        pendingTimeLeft = 0f;
        return t;
    }
    public void UnregisterPlayer(Transform t)
    {
        if (player == t) player = null;
    }
    public void RecordEnding(EndingType reason)
    {
        if (!data.endingsAchieved.Contains(reason)) data.endingsAchieved.Add(reason);
        WriteToDisk();
    }
    public void ApplyPendingPosition(Transform target)
    {
        if (!hasPendingPosition) return;

        target.SetPositionAndRotation(pendingPosition, pendingRotation);
        Physics.SyncTransforms();
        hasPendingPosition = false;
    }
    public void EndRun(EndingType ending)
    {
        List<EndingType> endings = data.endingsAchieved;
        if (!endings.Contains(ending)) endings.Add(ending);

        data = new SaveData();
        data.endingsAchieved = endings;
        WriteToDisk();
    }
    public void ApplyPendingDrink(SpeedModifier target)
    {
        if (!hasPendingDrink) return;

        target.SetDrink(pendingDrinkBonus, pendingDrinkTime);
        hasPendingDrink = false;
    }
    public List<SavedSoul> TakePendingGateSouls()
    {
        List<SavedSoul> list = pendingGateSouls;
        pendingGateSouls = new List<SavedSoul>();
        return list;
    }
    public List<SavedSoul> TakePendingSouls()
    {
        List<SavedSoul> list = pendingSouls;
        pendingSouls = new List<SavedSoul>();
        return list;
    }
}

