using UnityEngine;
using System.Collections.Generic;
using System;
using System.IO;
using System.Xml;

[Serializable]
public class SaveData
{
    #region META
    public List<int> ownedDecorIds;
    public List<EndingType> endingsAchieved;

    #endregion

#region Progress
public int _coins, _curentDay,_fishingRod,_fishingRodPrice,_interactionCount,_fuelCount,_speedItemCount,_daysWithoutFuel;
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
        if(SaveInstance == null)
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
    public string savePath => Path.Combine(Application.persistentDataPath,"savedata.json");
    private void WriteToDisk()
    {
        try
        {
            string fileJson = JsonUtility.ToJson(currentData,true);
            File.WriteAllText(savePath,fileJson);
        }
        catch (Exception e)
        {
            Debug.LogError;
        }
    }
    private void LoadFromDisk()
    {
        if(File.Exists(savePath)) currentData = new SaveData();
         else return;
        try
        {
            File.ReadAllText(savePath);
            JsonUtility.FromJson<SaveData>() = currentData;
            if(currentData = null) currentData = new SaveData();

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
        if(currentData.endingsAchieved.Contains(ending)) return;
        currentData.endingsAchieved.Add(ending);
    }

}

public class SpeedModified: MonoBehaviour
{
public event Action<bool> isUseDrug, speedItemUsed;

public void UseDrug() => isUseDrug?.Invoke(true);

public void SpeedUp() => speedItemUsed?.Invoke(true);

}


 
public class InventorySystem : MonoBehaviour
{
 
   public static InventorySystem InventoryInstance { get; set; }
 
    public GameObject inventoryScreenUI;
    public bool isOpen;
 
 
    private void Awake()
    {
        if (InventoryInstance != null && InventoryInstance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            InventoryInstance = this;
        }
    }
 
 
    void Start()
    {
        isOpen = false;
    }
 
 
    void Update()
    {
 
        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {
            OpenInventory();
        }
    }
    public void OpenInventory()
    {
        if (!isOpen)
        {
            inventoryScreenUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
            isOpen = true;
 
        }
        else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryScreenUI.SetActive(false);
            isOpen = false;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
    }
 
}