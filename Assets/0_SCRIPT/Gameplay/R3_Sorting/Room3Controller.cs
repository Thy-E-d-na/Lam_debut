using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum SortingPhase
{
    Free,
    Weigh,
    SortAiming,
    Throwing,
}
public class Room3Controller : MonoBehaviour, IRoomController
{
    #region ||-------INTERFACE------||
    public void ResetRoom()
    {
        ClearSoul();
        scale.ClearDisplay();
    }
    public void Freeze()
    {
        StopSorting();
        ClearSoul();
        scale.ClearDisplay();
        //foreach (var g in gates) if (g != null) g.ResetGate();
    }
    #endregion

    public List<CameraMngt> cams = new List<CameraMngt>();
    CameraMngt[] allCams;
    public bool HasSouls => bag != null && bag.Count > 0;
    public SortingPhase currentPhase { get; private set; } = SortingPhase.Free;

    GameObject player;
    public Vector3 CastPoint;
    public GameObject reticle3;
    [SerializeField] private float reticleStartDistance = 5f;
    [SerializeField] private float reticleHeight = 115f;
    [SerializeField] private CameraMngt roomZone;
    [SerializeField] private GameObject aimingCam;
    [SerializeField] private GameObject readyCam;
    [SerializeField] private KarmaScale scale;
    [SerializeField] private Transform plate;
    [SerializeField] private Collider aimArea;
    public bool isInRoom3;
    public bool isInSortingSession;

    public event Action OnWeigh;
    private SoulBag bag => player.GetComponent<SoulBag>();
    private SoulData currentSoul;
    [SerializeField] private SoulData soulPrefab;

    private void Start()
    {
        GameMngt.gmInstance.RegisterRoom(this);
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");
        isInSortingSession = false;
        thrower.OnSoulLanded += HandleSoulLanded;
        foreach (var g in gates) g.OnCleared += HandleCleared;
        RestoreGates();
    }
    private void Update()
    {
        if (!roomZone.isCamActive) return;
        else isInRoom3 = true;

        if (isInSortingSession && currentPhase == SortingPhase.Weigh)
        {

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (placing) return;
                SetPhase(SortingPhase.SortAiming);
            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (placing) return;
                SetSoulHeld(currentSoul, false);
                if (currentSoul != null) bag.ReturnBag(currentSoul);
                currentSoul = bag.TakeNext();
                scale.Weigh(currentSoul);
                if (currentSoul != null)
                {
                    FaceScale();
                    StartCoroutine(PlaceSoulRoutine(currentSoul));
                    OnWeigh?.Invoke();
                }
            }
        }
        else if (currentPhase == SortingPhase.SortAiming)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (currentSoul == null) currentSoul = bag.TakeNext();
                if (currentSoul == null) return;
                
                thrower.Throw(currentSoul, aim.StartPoint, reticle3.transform.position, aim.currentApex);
                currentSoul = null;
                scale.ClearDisplay();
                SetPhase(SortingPhase.Throwing);
            }
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                SetPhase(SortingPhase.Weigh);
            }
        }

    }


    #region ||-------SETUP N PHASE------||

    public void SetPhase(SortingPhase phase)
    {
        currentPhase = phase;
        if (currentPhase == SortingPhase.SortAiming || currentPhase == SortingPhase.Throwing)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Move_Rotate_Locked);
            aimingCam.SetActive(true);
        }
        else if (phase == SortingPhase.Weigh)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Jump_Locked);
            aimingCam.SetActive(false);
        }

        reticle3.SetActive(phase == SortingPhase.SortAiming);

        Vector3 pos = player.transform.position + player.transform.forward * reticleStartDistance;
        if (aimArea != null)
        {
            pos.y = aimArea.bounds.center.y;                               // compare only the horizontal position
            pos = aimArea.ClosestPoint(pos);                               // outside: pulled onto the edge, inside: unchanged
            pos = Vector3.MoveTowards(pos, aimArea.bounds.center, 0.5f);   // step a little inward, off the edge
        }
        pos.y = reticleHeight;
        reticle3.transform.position = pos;
    }


    public void StartSorting()
    {
        if (isInSortingSession || bag.Count == 0) return;
        foreach (var cam in cams)
        {
            if (cam.isCamActive) cam.DisableCam();
        }
        readyCam.SetActive(isInRoom3);
        isInSortingSession = true;
        SetPhase(SortingPhase.Weigh);

    }

    public void StopSorting()
    {
        if (!isInSortingSession) return;
        foreach (var cam in cams)
        {
            if (cam.isCamActive)
                cam.EnableCam();
        }
        isInSortingSession = false;
        player.GetComponent<basicMovement>().SetState(PlayerState.Normal);
        reticle3.SetActive(false);
        currentPhase = SortingPhase.Free;
        aimingCam.SetActive(false);
        readyCam.SetActive(false);
        if (currentSoul != null)
        {
            bag.ReturnBag(currentSoul);
            SetSoulHeld(currentSoul, false);
            scale.ClearDisplay();
            currentSoul = null;
        }
    }
    #endregion


    #region||-------SCALE------||
    [SerializeField] private Transform soulHoldPoint;
    [SerializeField] private float releaseDelay = 0.8f;
    bool placing;
    void SetSoulHeld(SoulData soul, bool held)
    {
        if (soul == null) return;
      
        if (soul.TryGetComponent(out NavMeshAgent agent))
        {
            agent.enabled = !held;
            if (!held && NavMesh.SamplePosition(soul.transform.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                agent.Warp(hit.position);
        }
        if (soul.TryGetComponent(out Rigidbody rb)) rb.isKinematic = held;
    }

    void FaceScale()
    {
        Vector3 dir = plate.position - player.transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        player.transform.rotation = Quaternion.LookRotation(dir);
    }
    IEnumerator PlaceSoulRoutine(SoulData soul)
    {
        placing = true;
        SetSoulHeld(soul, true);
        soul.transform.SetParent(soulHoldPoint);
        soul.transform.localPosition = Vector3.zero;
        yield return new WaitForSeconds(releaseDelay);
        soul.transform.SetParent(null);
        soul.transform.position = plate.position;
        placing = false;
    }

    private void RestoreGates()
    {
        if (SaveMngt.SaveInstance == null) return;

        foreach (SavedSoul s in SaveMngt.SaveInstance.TakePendingGateSouls())
        {
            if (s.gate < 0 || s.gate >= gates.Length) continue;

            SoulData soul = Instantiate(soulPrefab, s.pos, Quaternion.identity);
            if (s.weighed) soul.SetData(new SortedSoul(s.tag, s.karma));
            soul.isThrown = true;
            soul.GetComponent<SoulMovement>().enabled = false;
            if (soul.TryGetComponent(out NavMeshAgent agent)) agent.enabled = false;
            gates[s.gate].RestoreSoul(soul);
        }
    }
    #endregion

    #region||-------SUMMARY------||
    [SerializeField] private Gate[] gates;

    void HandleCleared(GateType gate, List<SortedSoul> souls, bool overflow)
    {
        var core = CoreMngt.CoreInstance;
        foreach (var soul in souls)
        {
            if (soul != null && Matches(soul.tag, gate)) core.SoulClassified();
            else core.Deadlock();
        }
        if (overflow) core.Deadlock();
    }

    private bool Matches(SoulTag tag, GateType gate)
    {
        return (tag == SoulTag.Good && gate == GateType.Good)
        || (tag == SoulTag.Mid && gate == GateType.Mid)
        || (tag == SoulTag.Special && gate == GateType.Mid)
        || (tag == SoulTag.Bad && gate == GateType.Bad);


    }

    void ClearSoul()
    {
        bag.ClearBag();
        if (currentSoul != null) Destroy(currentSoul.gameObject);
        currentSoul = null;
    }

    #endregion

    #region||-------THROW------||
    [Header("LostSoul")]
    [SerializeField] private float flyAwayRadius = 1.5f;
    [SerializeField] private float flyAwayHeight = 50f;
    [SerializeField] private float flyAwayDuration = 2f;

    [Header("Throw")]
    [SerializeField] private SoulThrower thrower;
    [SerializeField] private SortingAimController aim;
    void HandleSoulLanded(SoulData s)
    {
        if (s != null && !IsInAnyGate(s))
            HandleMissedSoul(s);
        if (bag.Count == 0) StopSorting();
        else SetPhase(SortingPhase.SortAiming);

    }

    void HandleMissedSoul(SoulData soul)
    {
        soul.isThrown = false;
        soul.gameObject.AddComponent<LostSoul>().Begin(flyAwayRadius, flyAwayHeight, flyAwayDuration);
    }
    bool IsInAnyGate(SoulData soul)
    {
        foreach (var gate in gates)
            if (gate.Has(soul)) return true;
        return false;
    }

    private void OnDestroy()
    {
        thrower.OnSoulLanded -= HandleSoulLanded;
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.UnregisterRoom(this);
        foreach (var g in gates) if (g != null) g.OnCleared -= HandleCleared;
    }

    #endregion


    public void ExportGates(List<SavedSoul> list)
    {
        for (int i = 0; i < gates.Length; i++)
        {
            gates[i].ExportTo(list, i);
        }
    }
}


#region


#endregion