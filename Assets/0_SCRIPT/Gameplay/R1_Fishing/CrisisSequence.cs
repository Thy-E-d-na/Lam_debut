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
    [Header("Speed sets by hands near bait")]
    [SerializeField] private float handCountRadius = 20f;
    [SerializeField] private int fewHands = 3;   // fewer than this -> slow set
    [SerializeField] private int manyHands = 5;  // more than this -> fast set
    private readonly LevelData[] slowSet =
    {
        new LevelData { lv = 1, speedMulti = 0.8f,   notesCount = 1 }, //5f
        new LevelData { lv = 2, speedMulti = 0.75f, notesCount = 2 }, //4.5f
        new LevelData { lv = 3, speedMulti = 0.6f,   notesCount = 3 }, //4f
        new LevelData { lv = 4, speedMulti = 0.5f,   notesCount = 4 }, //3f
        new LevelData { lv = 5, speedMulti = 0.4f, notesCount = 5 }, //2.5f
    };

    private readonly LevelData[] medSet =
    {
        new LevelData { lv = 1, speedMulti = 1f,   notesCount = 1 }, //5f
        new LevelData { lv = 2, speedMulti = 0.8f, notesCount = 2 }, //4.5f
        new LevelData { lv = 3, speedMulti = 0.7f,   notesCount = 3 }, //4f
        new LevelData { lv = 4, speedMulti = 0.65f,   notesCount = 4 }, //3f
        new LevelData { lv = 5, speedMulti = 0.5f, notesCount = 5 }, //2.5f
    };
    private readonly LevelData[] fastSet =
    {
        new LevelData { lv = 1, speedMulti = 1.5f,   notesCount = 1 }, //5f
        new LevelData { lv = 2, speedMulti = 1.2f, notesCount = 2 }, //4.5f
        new LevelData { lv = 3, speedMulti = 1f,   notesCount = 3 }, //4f
        new LevelData { lv = 4, speedMulti = 0.8f,   notesCount = 4 }, //3f
        new LevelData { lv = 5, speedMulti = 0.6f, notesCount = 5 }, //2.5f
    };
    private readonly LevelData[] hyperSet =
    {
        new LevelData { lv = 1, speedMulti = 1.8f,   notesCount = 1 }, //5f
        new LevelData { lv = 2, speedMulti = 1.5f, notesCount = 2 }, //4.5f
        new LevelData { lv = 3, speedMulti = 1.2f,   notesCount = 3 }, //4f
        new LevelData { lv = 4, speedMulti = 1f,   notesCount = 4 }, //3f
        new LevelData { lv = 5, speedMulti = 0.8f, notesCount = 5 }, //2.5f
    };
    private LevelData[] currentSet;
    private static readonly Dictionary<int, KeyCode> Note = new Dictionary<int, KeyCode>
    {
        { 0, KeyCode.UpArrow },
        { 1, KeyCode.DownArrow },
        { 2, KeyCode.LeftArrow },
        { 3, KeyCode.RightArrow }
    };

    public List<int> notes = new List<int>();
    private List<int> randomNote = new List<int>(); //avoid same note triple in a row
    private List<BtnController> buttons = new List<BtnController>();
    public List<Image> soulObtain = new List<Image>();

    int currentLevel;
    bool finishSequence, isInActivator;
    int index = 0;
    public bool isRoundActive;
    private bool waitingConfirm;

    [SerializeField] private List<NoteData> noteData;
    [SerializeField] private Transform noteContainer;
    [SerializeField] private float resolveDelay = 0.8f;
    [SerializeField] private float crisisStartDelay = 1.5f;
    [SerializeField] private ParticleSystemSCript passVfx;
    [SerializeField] private ParticleSystemSCript failedVfx;
    [SerializeField] private ParticleSystemSCript catchVfx;
    [SerializeField] protected GameObject soulObtainPnl;
    [SerializeField] private TutorialPopup crisisTutorial;
    public bool ObtainPnl => soulObtainPnl.activeInHierarchy;
    private RhythmController rhythmController;
    private BaitCaster baitCaster;
    private Room1Controller room1;
    private int obtainedIndex;

    #region ||------EVENTS-------||
    public event Action OnCrisisStart;
    public event Action<bool> PassOrFail;
    public event Action OnCrisisEnd;
    public event Action OnCatch;
    public event Action<KeyCode> OnArrowCorrect;
    public event Action OnReelPass;
    public event Action OnArrowWrong;
    public event Action OnReelFail;
    public event Action OnRodBroken;
    #endregion

    private void Start()
    {
        currentSet = fastSet;
        currentLevel = 1;
        rhythmController = GetComponent<RhythmController>();
        baitCaster = GetComponent<BaitCaster>();
        room1 = FindAnyObjectByType<Room1Controller>();
        rhythmController.OnExit += CrisisOutCome;
        baitCaster.OnBaitLand += HandleBaitLanded;
        room1.OnSessionEnd += AbortCrisis;
    }

    private void Update()
    {
        if (isRoundActive)
        {
            NoteChecker();
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CrisisOutCome();
            }
        }
        if (waitingConfirm && Input.GetKeyDown(KeyCode.Return))
        {
            HideObtain();
            OnCrisisEnd?.Invoke();
            GameMngt.gmInstance.SetDayTimerPaused(false);
            return;
        }
    }
    private LevelData GetLvData(int n) => currentSet[n - 1];

    private void OnDestroy()
    {
        rhythmController.OnExit -= CrisisOutCome;
        baitCaster.OnBaitLand -= HandleBaitLanded;
        room1.OnSessionEnd -= AbortCrisis;
    }

    #region ||-------Set up--------||
    [SerializeField] private int crowdHands = 8; // more than this -> hyper set
    void HandleBaitLanded(Vector3 p)
    {
        int nearHands = Fish_Soul.CountNear(p, handCountRadius);
        string setName;

        if (nearHands < fewHands) { currentSet = slowSet; setName = "slow"; }   // 0-2 hands
        else if (nearHands <= manyHands) { currentSet = medSet; setName = "med"; }    // 3-5 hands
        else if (nearHands <= crowdHands) { currentSet = fastSet; setName = "fast"; }   // 6-8 hands
        else { currentSet = hyperSet; setName = "hyper"; }  // 9+ hands

        Debug.Log($"[Crisis] hands near bait: {nearHands} -> {setName} set");
        StartCrisis();
    }
    private void StartCrisis()
    {
        GameMngt.gmInstance.SetDayTimerPaused(true);
        currentLevel = 1;
        OnCrisisStart?.Invoke();
        StartCoroutine(Delay(crisisStartDelay));
        if (crisisTutorial != null) crisisTutorial.Trigger();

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
        if (noteContainer != null)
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
        CleanupCrisis();
        ShowObtain();
        OnCatch?.Invoke();
    }
    void ShowObtain()
    {
        obtainedIndex = UnityEngine.Random.Range(0, soulObtain.Count);
        catchVfx.PlayVFX();
        soulObtainPnl.SetActive(true);
        soulObtain[obtainedIndex].gameObject.SetActive(true);
        waitingConfirm = true;
    }
    void HideObtain()
    {
        soulObtainPnl.SetActive(false);
        soulObtain[obtainedIndex].gameObject.SetActive(false);
        waitingConfirm = false;
    }
    void CleanupCrisis()
    {
        rhythmController.StopSequence();
        rhythmController.StopCrisis();
        foreach (Transform child in noteContainer)
        { Destroy(child.gameObject); }
        buttons.Clear();
        isRoundActive = false;
        baitCaster.HideBait();
    }
    void AbortCrisis()
    {
        StopAllCoroutines();
        CleanupCrisis();
        if (waitingConfirm) HideObtain();
        GameMngt.gmInstance.SetDayTimerPaused(false);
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
            OnArrowCorrect?.Invoke(Note[pressedKey]);
        }
        else
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].SetSuccess(false);
            }
            index = 0;
            OnArrowWrong?.Invoke();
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
            return;
        }
        StartCoroutine(Delay(resolveDelay));
    }

    private void CrisisOutCome()
    {
        if (!isRoundActive) return;
        isRoundActive = false;
        if (rhythmController.isInZone && finishSequence)
        {
            passVfx.PlayVFX();
            OnReelPass?.Invoke();
            Pass();
        }
        else //branch FAIL
        {
            failedVfx.PlayVFX();
            foreach (Transform child in noteContainer)
            {
                Destroy(child.gameObject);
            }
            buttons.Clear();
            currentLevel++;
            if (currentLevel > 5)
            {
                OnRodBroken?.Invoke(); // NEW: the last fail breaks the rod
                CoreMngt.CoreInstance.BrokenRod();
                CleanupCrisis();
                OnCrisisEnd?.Invoke();
                GameMngt.gmInstance.SetDayTimerPaused(false);
                return;
            }
            OnReelFail?.Invoke(); // MOVED here: normal fail, the rod is still fine
            StartCoroutine(Delay(resolveDelay));
        }
    }
    #endregion


    #region ||------ resolving -------|| 

    IEnumerator Delay(float t)
    {
        yield return new WaitForSeconds(t);
        StartNewRound();
    }

    #endregion
}

#region ||------ -------||

#endregion