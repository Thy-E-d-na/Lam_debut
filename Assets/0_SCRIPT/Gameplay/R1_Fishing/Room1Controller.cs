using UnityEngine;
using System.Collections.Generic;
using System;

public enum FishingPhase
{
    Ready,
    Aiming,
    Casting,
    Crisis,
}
#region ||------ -------||

#endregion
public class Room1Controller : MonoBehaviour, IRoomController
{
    public List<CameraMngt> cams = new List<CameraMngt>();
    CameraMngt[] allCams;
    public bool isFishingSessionActive = false;
    GameObject player;
    public Vector3 CastPoint;
  
    [SerializeField] private CrisisSequence crisis;
    [SerializeField] private GameObject reticle;
    [SerializeField] private float reticleStartDistance = 50f;
    [SerializeField] private GameObject crisisCam;
    [SerializeField] private GameObject castingCam;
    [SerializeField] private GameObject aimingCam;
    [SerializeField] private GameObject readyCam;

    #region ||-------EVENTS------||

    public event Action OnCastStart;
    public event Action OnSessionEnd;
    public event Action<FishingPhase> OnPhaseChanged;
    private void HandleCrisisStart() => SetPhase(FishingPhase.Crisis); //what happen as crisis flag from CrisisSequence call
    private void HandleCrisisEnd()
    {

        if (CoreMngt.CoreInstance.EquipRodFromBag()) SetPhase(FishingPhase.Aiming);
        else StopFishing();
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.UnregisterRoom(this);
        crisis.OnCrisisStart -= HandleCrisisStart;
        crisis.OnCrisisEnd -= HandleCrisisEnd;
    }

    #endregion

   
    public Transform Reticle => reticle.transform;
    private void Start()
    {
        GameMngt.gmInstance.RegisterRoom(this);
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");

        //event 
        crisis.OnCrisisStart += HandleCrisisStart;
        crisis.OnCrisisEnd += HandleCrisisEnd;
    }
    private void Update()
    {
        if (!isFishingSessionActive) return;
        if(currentPhase == FishingPhase.Ready && Input.GetKeyDown(KeyCode.Space))
        {
            SetPhase(FishingPhase.Aiming); 
            aimingCam.SetActive(true);
        }  
        else if (currentPhase == FishingPhase.Aiming && Input.GetKeyDown(KeyCode.Space))
        {
            CastPoint = reticle.transform.position;
            SetPhase(FishingPhase.Casting);
            OnCastStart?.Invoke();
        }
    }

    #region ||-------interface------||
    public void ResetRoom()
    {

    }
    public void Freeze()
    {
        if (isFishingSessionActive)
            StopFishing();
    }
    #endregion


    public FishingPhase currentPhase { get; private set; } = FishingPhase.Ready;
    public void SetPhase(FishingPhase phase)
    {
        currentPhase = phase;
        if (phase == FishingPhase.Ready)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Move_Locked);
            readyCam.SetActive(phase == FishingPhase.Ready);
        }
        else
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Move_Rotate_Locked);
        }
        
        reticle.SetActive(phase == FishingPhase.Aiming);
        Vector3 pos = player.transform.position + player.transform.forward * reticleStartDistance;
        pos.y = 105f;
        reticle.transform.position = pos;
        castingCam.gameObject.SetActive(phase == FishingPhase.Casting); 
        crisisCam.gameObject.SetActive(phase == FishingPhase.Crisis);
        OnPhaseChanged?.Invoke(phase);
    }
  
    public bool StartFishing()
    {
        if(!CoreMngt.CoreInstance.EquipRodFromBag()) return false;

        foreach (var cam in cams)
        {
            if (cam.isCamActive) cam.DisableCam();
        }
        isFishingSessionActive = true;
        SetPhase(FishingPhase.Ready);
        return true;
    }
    public void StopFishing()
    {
        foreach (var cam in cams)
        {
            if (cam.isCamActive)
                cam.EnableCam();
        }
        isFishingSessionActive = false;
        currentPhase = FishingPhase.Ready;
        reticle.SetActive(false);
        castingCam.SetActive(false);
        crisisCam.SetActive(false);
        aimingCam.SetActive(false);
        readyCam.SetActive(false);
        player.GetComponent<basicMovement>().SetState(PlayerState.Normal);
        OnSessionEnd?.Invoke();

    }

}
