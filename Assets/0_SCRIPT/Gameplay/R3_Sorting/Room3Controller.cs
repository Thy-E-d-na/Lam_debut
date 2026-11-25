using System.Collections.Generic;
using UnityEngine;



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
        Debug.Log("Room 3 has been reset.");
    }
    public void Freeze()
    {
        Debug.Log("Room 3 has been frozen.");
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
    [SerializeField] private KarmaScale scale;
    public bool isInRoom3;
    public bool isInSortingSession;


    [Header("Throw")]
    [SerializeField] private SoulThrower thrower;
    [SerializeField] private SortingAimController aim;
    private SoulBag bag => player.GetComponent<SoulBag>();
    private SoulData currentSoul;

    private void Start()
    {
        GameMngt.gmInstance.RegisterRoom(this);
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");
        isInSortingSession = false;
        thrower.OnSoulLanded += HandleSoulLanded;
    }
    private void Update()
    {
        if (!roomZone.isCamActive) return;
        else isInRoom3 = true;

        if (isInSortingSession && currentPhase == SortingPhase.Weigh)
        {

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SetPhase(SortingPhase.SortAiming);
            }
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (currentSoul != null) bag.ReturnBag(currentSoul);
                currentSoul = bag.TakeNext();
                scale.Weigh(currentSoul);
                Debug.Log(bag.Count);
            }
        }
        else if (currentPhase == SortingPhase.SortAiming)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if(currentSoul == null) currentSoul = bag.TakeNext();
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
            Debug.Log($"throw {bag.souls.Count}");
        }
        else if (phase == SortingPhase.Weigh)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Jump_Locked);
            aimingCam.SetActive(false);
        }

        reticle3.SetActive(phase == SortingPhase.SortAiming);
        Vector3 pos = player.transform.position + player.transform.forward * reticleStartDistance;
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
        if (currentSoul != null)
        {
            bag.ReturnBag(currentSoul);
            scale.ClearDisplay();
            currentSoul = null;
        }
    }
    #endregion


    #region||-------THROW------||

    void HandleSoulLanded(SoulData s)
    {
        if(bag.Count == 0) StopSorting();
        else SetPhase(SortingPhase.SortAiming);
        
    }

    private void OnDestroy()
    {
        thrower.OnSoulLanded -= HandleSoulLanded;
        if(GameMngt.gmInstance != null)  GameMngt.gmInstance.UnregisterRoom(this);
    }

    #endregion
}


#region


#endregion