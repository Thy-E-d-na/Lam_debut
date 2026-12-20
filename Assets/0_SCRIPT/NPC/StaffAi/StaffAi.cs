
using UnityEngine;
using UnityEngine.AI;
enum StaffState 
{ 
    Chase, 
    FollowPortal, 
    Patrol, 
    Hunt,
    FinalChase
}
public class StaffAi : MonoBehaviour
{
    [SerializeField] float huntTime = 60f;
    [SerializeField] float huntSpeed = 15f;
    [SerializeField] float behindDistance = 30f;
    [SerializeField] float huntRewarpDistance = 45f;

    [SerializeField] float chaseSpeed = 10f;
    [SerializeField] float chaseRange = 50f;

    [SerializeField] float patrolSpeed = 7f;
    [SerializeField] float patrolRadius = 50f;
    [SerializeField] float patrolTimeMin = 10f;
    [SerializeField] float patrolTimeMax = 15f;

    [SerializeField] float catchRange = 3f;
    [SerializeField] float loseSightRange = 60f;
    [SerializeField] float rewarpRetryDelay = 1f;
    [SerializeField] float dangerRange = 10f;

    [SerializeField] private GameObject dangerPnl;
    float rewarpTimer;

    static readonly float[] behindAngles = { 180f, 150f, 210f, 120f, 240f, 90f, 270f };
    FinPortal pendingPortal;
    Transform player;
    NavMeshAgent agent;
    FinalEncounterController final;
    StaffState currentState;
    float patrolTimer;
    Vector3 patrolCenter;

    private void OnEnable()
    {
        FinPortal.OnPlayerUsedPortal += HandlePortalUsed;
    }

    private void OnDisable()
    {
        FinPortal.OnPlayerUsedPortal -= HandlePortalUsed;
    }

    void HandlePortalUsed(FinPortal portal)
    {
        pendingPortal = portal;
    }
    void Start()
    {
        final =FindAnyObjectByType<FinalEncounterController>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        ChangeState(SelectState());
    }
    private void Update()
    {
        if (final.Phase != FinalPhase.Escape)
        {
            dangerPnl.SetActive(false);
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);
        dangerPnl.SetActive(dist <= dangerRange);

        if (dist <= catchRange)
        {
            final.Caught();
            return;
        }

        StaffState next = SelectState();
        if (next != currentState) ChangeState(next);
        TickState();
    }


    StaffState SelectState() //Selector in BT
    {
        if (final.TimeLeft <= huntTime) return StaffState.FinalChase;
        if (InRange()) return StaffState.Chase;
        if (pendingPortal != null) return StaffState.FollowPortal;
        return StaffState.Patrol;
    }
    void FinalChase()
    {
        if(SelectState() == StaffState.FinalChase) agent.enabled = false;
    }
    bool InRange()
    {
        var dist = Vector3.Distance(transform.position, player.position);
        float range = currentState == StaffState.Chase ? loseSightRange : chaseRange;
        return dist <= range;
    }
    void ChangeState(StaffState next)
    {
        currentState = next;
        EnterState(next);
    }
    void EnterState(StaffState s)
    {
        switch (s)
        {
            case StaffState.Chase:
                agent.speed = chaseSpeed;
                break;
            case StaffState.Patrol:
                agent.speed = patrolSpeed;
                patrolTimer = Random.Range(patrolTimeMin, patrolTimeMax);
                patrolCenter = transform.position;
                PickPatrolPoint();
                break;
            case StaffState.Hunt:
                agent.speed = huntSpeed;
                pendingPortal = null;
                WarpBehindPlayer();
                break;
            case StaffState.FollowPortal:
                agent.speed = chaseSpeed;
                agent.SetDestination(pendingPortal.transform.position);
                break;
        }
    }
    void PickPatrolPoint()
    {
        Vector3 random = patrolCenter + Random.insideUnitSphere * patrolRadius;
       if(NavMesh.SamplePosition(random, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
    void TickState()
    {
        switch(currentState)
        {
            case StaffState.Chase:
                agent.SetDestination(player.position);
                break;
            case StaffState.Patrol:
                patrolTimer -= Time.deltaTime;
                if(Arrived()) PickPatrolPoint();
                if (patrolTimer <= 0)
                {
                    patrolTimer = Random.Range(patrolTimeMin, patrolTimeMax);
                }
                break;
            case StaffState.FollowPortal:
                if (Arrived()) WarpToRandomDestination();
                break;
            case StaffState.Hunt:
                rewarpTimer -= Time.deltaTime;
                if (rewarpTimer <= 0f && Vector3.Distance(transform.position, player.position) > huntRewarpDistance)
                {
                    if (!WarpBehindPlayer()) rewarpTimer = rewarpRetryDelay;
                }
                agent.SetDestination(player.position);
                break;
        }
    }
    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
    }
    void WarpToRandomDestination()
    {
        Portal[] list = pendingPortal.Destinations;
        int i = Random.Range(0, list.Length);
        Vector3 target = list[i].ArrivalPoint.position;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
            Debug.Log($"[Staff] warped to {list[i].PortalName}");
        }
        else
        {
            Debug.LogError("[Staff] no NavMesh at destination");
        }

        pendingPortal = null;
    }
    bool WarpBehindPlayer()
    {
        foreach (float angle in behindAngles)
        {
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * player.forward;
            Vector3 spot = player.position + dir * behindDistance;

            if (NavMesh.SamplePosition(spot, out NavMeshHit hit, 10f, NavMesh.AllAreas)
                && Vector3.Distance(hit.position, player.position) >= behindDistance * 0.5f)
            {
                agent.Warp(hit.position);
                Debug.Log($"[Staff] warped near player (angle {angle})");
                return true;
            }
        }

        Debug.LogWarning("[Staff] no valid spot near player");
        return false;
    }
}
