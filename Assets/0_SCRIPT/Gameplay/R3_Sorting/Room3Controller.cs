using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;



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

    public SortingPhase currentPhase { get; private set; } = SortingPhase.Free;

    GameObject player;
    public Vector3 CastPoint;
    public GameObject reticle3;
    [SerializeField] private float reticleStartDistance = 10f;
    [SerializeField] private CameraMngt roomZone;

    public bool isInRoom3;
    public bool isInSortingSession;


    private void Start()
    {
        allCams = FindObjectsByType<CameraMngt>();
        cams.AddRange(allCams);
        player = GameObject.FindGameObjectWithTag("Player");
        isInSortingSession = false;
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
                Debug.Log(currentPhase);
            }
        }
        else if (currentPhase == SortingPhase.SortAiming)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SetPhase(SortingPhase.Throwing);
            }
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                SetPhase(SortingPhase.Weigh);
            }
        }
        else if (currentPhase == SortingPhase.Throwing)
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                SetPhase(SortingPhase.Free);
            }
        }
    }

    public void SetPhase(SortingPhase phase)
    {
        currentPhase = phase;
        if (currentPhase == SortingPhase.SortAiming || currentPhase == SortingPhase.Throwing)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Move_Rotate_Locked);
        }
        else if (phase == SortingPhase.Weigh)
        {
            player.GetComponent<basicMovement>().SetState(PlayerState.Jump_Locked);
        }
        
        reticle3.SetActive(phase == SortingPhase.SortAiming);
        Vector3 pos = player.transform.position + player.transform.forward * reticleStartDistance;
        reticle3.transform.position = pos;
    }


    public void StartSorting()
    {
        foreach (var cam in cams)
        {
            if (cam.isCamActive) cam.DisableCam();
        }
        isInSortingSession = true;
        SetPhase(SortingPhase.Weigh);

    }

    public void StopSorting()
    {
        foreach (var cam in cams)
        {
            if (cam.isCamActive)
                cam.EnableCam();
        }
        isInSortingSession = false;
        player.GetComponent<basicMovement>().SetState(PlayerState.Normal);
        reticle3.SetActive(false);
        currentPhase = SortingPhase.Weigh;
    }
}


#region


#endregion