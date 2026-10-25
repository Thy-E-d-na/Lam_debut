using UnityEngine;
using System.Collections.Generic;
using System;
using System.IO;

[Serializable]
public class SaveData
{
    #region META
    public List<int> ownedDecorIds;
    public List<EndingType> endingsAchieved;

    #endregion

    #region Progress
    public int _coins, _curentDay, _fishingRod, _fishingRodPrice, _interactionCount, _fuelCount, _speedItemCount, _daysWithoutFuel;
    public bool _usedFuelToday, _usedSpeedItemToday;


    #endregion

    public SaveData()
    {
        ownedDecorIds = new List<int>();
        endingsAchieved = new List<EndingType>();
    }
}
public class SaveMngt : MonoBehaviour
{
    public static SaveMngt SaveInstance;
    public int UnlockedEndingCount => currentData.endingsAchieved.Count;
    void Awake()
    {
        if (SaveInstance == null)
        {
            SaveInstance = this;
            DontDestroyOnLoad(gameObject);
            currentData = new SaveData();
        }
        else
        {
            Destroy(gameObject);
        }

    }
    private SaveData currentData;
    public string savePath => Path.Combine(Application.persistentDataPath, "savedata.json");
    private void WriteToDisk()
    {
        try
        {
            string fileJson = JsonUtility.ToJson(currentData, true);
            File.WriteAllText(savePath, fileJson);
        }
        catch (Exception e)
        {
        }
    }
    private void LoadFromDisk()
    {
        if (File.Exists(savePath))
        {
            currentData = new SaveData();
            return;
        }
        try
        {
            string fileJson = File.ReadAllText(savePath);
            JsonUtility.FromJson<SaveData>(fileJson);
            if (currentData == null) currentData = new SaveData();

        }
        catch
        {
            Debug.LogWarning("fuck up");
            currentData = new SaveData();

        }


    }

    public void SaveProgress() => CoreMngt.CoreInstance.ExportState(currentData);
    public void LoadProgress() => CoreMngt.CoreInstance.ImportState(currentData);
    public void SaveEnds(EndingType e)
    {
        if (currentData.endingsAchieved.Contains(e)) return;
        currentData.endingsAchieved.Add(e);
    }

}

