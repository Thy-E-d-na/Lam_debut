using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#region enum - struct


[Serializable]
public struct LevelData
{
    public int lv;
    public float speedMulti;
    public int notesCount;
}

public enum CrisisState
{
    Idle,
    Resolving,
    Catch,
    Break,
}

[Serializable]
public struct NoteData
{
    public GameObject arrowObj;
}

#endregion


[RequireComponent(typeof(RhythmController))]
public class CrisisSequence : MonoBehaviour
{
    private readonly LevelData[] levelData =
    {
        new LevelData { lv = 1, speedMulti = 1f,   notesCount = 1 }, //5f
        new LevelData { lv = 2, speedMulti = 0.8f, notesCount = 2 }, //4.5f
        new LevelData { lv = 3, speedMulti = 0.6f,   notesCount = 3 }, //4f
        new LevelData { lv = 4, speedMulti = 0.4f,   notesCount = 4 }, //3f
        new LevelData { lv = 5, speedMulti = 0.2f, notesCount = 5 }, //2.5f
    };

    private static readonly Dictionary<int, KeyCode> Note = new Dictionary<int, KeyCode>
    {
        { 0, KeyCode.UpArrow },
        { 1, KeyCode.DownArrow },
        { 2, KeyCode.LeftArrow },
        { 3, KeyCode.RightArrow }
    };

    public List<int> notes = new List<int>();
    private List<int> randomNote = new List<int>(); //avoid same note triple in a row

    int currentLevel;
    bool finishSequence, isInActivator;
    int index = 0;
    public bool isRoundActive;

    public event Action OnCrisisStart;
    public event Action<bool> PassOrFail;

    private RhythmController rhythmController;

    [SerializeField] private Transform noteContainer;
    private LevelData GetLvData(int n) => levelData[n - 1];

    [SerializeField] private List<NoteData> noteData;
    private List<BtnController> buttons = new List<BtnController>();

    private void Start()
    {
        currentLevel = 1;
        rhythmController = GetComponent<RhythmController>();
        rhythmController.OnExit += CrisisOutCome;

    }
  
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.C)) CrisisInit();
        if (isRoundActive)
        {
            NoteChecker();
            if (Input.GetKeyDown(KeyCode.Space))
            {
               CrisisOutCome();
            }
        }
    }
    
    
    private void OnDestroy()
    {
        rhythmController.OnExit -= CrisisOutCome;
    }



    #region Set up
    public event Action OnCrisisEnd;



    private void CrisisInit()
    {
        currentLevel = 1;
        OnCrisisStart?.Invoke();
        StartNewRound();
    }

    void StartNewRound()
    {
        GenerateNotes(GetLvData(currentLevel).notesCount);
        finishSequence = false;
        isInActivator = false;
        isRoundActive = true;
        index = 0;
        rhythmController.StartRound(GetLvData(currentLevel).speedMulti);
        Spawner();
    }
    public void GenerateNotes(int count)
    {
        notes.Clear();
        for (int i = 0; i < count; i++)
        {
            randomNote.Clear();
            bool lastTwoSame = i >= 2 && notes[i - 1] == notes[i - 2];
            foreach (int key in Note.Keys)
            {
                if (lastTwoSame && key == notes[i - 1]) continue;
                randomNote.Add(key);
            }
            notes.Add(randomNote[UnityEngine.Random.Range(0, randomNote.Count)]);

        }
    }
    void Spawner()
    {
        if(noteContainer != null)
        {
            foreach (Transform child in noteContainer)
            {
                Destroy(child.gameObject);
            }
            buttons.Clear();
        }
       
        foreach (var note in notes)
        {
            for (int i = 0; i < noteData.Count; i++)
            {
                if (i == note)
                {
                    var obj = Instantiate(noteData[i].arrowObj, noteContainer);
                    buttons.Add(obj.GetComponent<BtnController>());
                }
            }
        }
    }
    void EndCrisisUI()
    {
        rhythmController.StopSequence();
        rhythmController.StopCrisis();
        foreach(Transform child in noteContainer)
            { Destroy(child.gameObject); }
        buttons.Clear();
        isRoundActive = false;
        OnCrisisEnd?.Invoke();
    }

    #endregion


    #region Evaluate

    void NoteChecker()
    {
        if (notes == null || index >= notes.Count) return;

        int pressedCount = 0;
        int pressedKey = -1;

        foreach (var arrow in Note)
        {
            if (Input.GetKeyDown(arrow.Value))
            {
                pressedCount++;
                pressedKey = arrow.Key;

            }
        }
        if (pressedCount == 0) return;
        if (pressedCount == 1 && notes[index] == pressedKey)
        {
            buttons[index].SetSuccess(true);
            index++;

        }
        else
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].SetSuccess(false);
            }
            index = 0;
        }
        if (index >= notes.Count)
        {
            finishSequence = true;
        }

    }
    void Pass()
    {
        currentLevel--;
        if (currentLevel < 1)
        {
            EndCrisisUI();
            Debug.Log("catch fish");
            return;
        }
        Debug.Log("PASS, level:" + currentLevel);
        StartCoroutine(Delay());
    }

    private void CrisisOutCome()
    {
        if (!isRoundActive) return;
        isRoundActive = false;
        if (rhythmController.isInZone && finishSequence) Pass();

        else //branch FAIL
        {
            foreach (Transform child in noteContainer)
            {
                Destroy(child.gameObject);
            }
            buttons.Clear();
            currentLevel++;
            if (currentLevel > 5)
            {
                CoreMngt.CoreInstance.BrokenRod();
                EndCrisisUI();
                
                Debug.Log("Break");
                return;
            }
            Debug.Log("FAILED, LEVEL: " + currentLevel);
            StartCoroutine(Delay());
        }
    }
    #endregion


    #region resolving

    [SerializeField] private float resolveDelay = 0.8f;
    

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(resolveDelay);
        StartNewRound();
    }

    #endregion
}

#region

#endregion