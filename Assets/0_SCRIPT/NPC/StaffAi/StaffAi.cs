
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
    [Header("Final chase (last seconds, ignores NavMesh)")]
    [SerializeField] float huntTime = 60f;
    [SerializeField] float huntSpeed = 15f;
    [SerializeField] float behindDistance = 30f;
    [SerializeField] float huntRewarpDistance = 45f;

    [Header("Chase")]
    [SerializeField] float chaseSpeed = 10f;
    [SerializeField] float chaseRange = 50f;
    [SerializeField] float loseSightRange = 60f;

    [Header("Patrol")]
    [SerializeField] float patrolSpeed = 7f;
    [SerializeField] float patrolRadius = 50f;

    [Header("Catch")]
    [SerializeField] float catchRange = 3f;
    [SerializeField] float dangerRange = 10f;
    [SerializeField] private GameObject dangerPnl;

    FinPortal pendingPortal;
    Transform player;
    NavMeshAgent agent;
    FinalEncounterController final;
    StaffState currentState;
    Vector3 patrolCenter;

    private void OnEnable() => FinPortal.OnPlayerUsedPortal += HandlePortalUsed;
    private void OnDisable() => FinPortal.OnPlayerUsedPortal -= HandlePortalUsed;

    void HandlePortalUsed(FinPortal portal) => pendingPortal = portal;

    void Start()
    {
        final = FindAnyObjectByType<FinalEncounterController>();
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

    StaffState SelectState()
    {
        if (currentState == StaffState.FinalChase) return StaffState.FinalChase;
        if (final.Phase == FinalPhase.Escape && final.TimeLeft <= huntTime) return StaffState.FinalChase;
        if (InRange()) return StaffState.Chase;
        if (pendingPortal != null) return StaffState.FollowPortal;
        return StaffState.Patrol;
    }

    bool InRange()
    {
        float dist = Vector3.Distance(transform.position, player.position);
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
                patrolCenter = transform.position;
                PickPatrolPoint();
                break;
            case StaffState.FollowPortal:
                agent.speed = chaseSpeed;
                agent.SetDestination(pendingPortal.transform.position);
                break;
            case StaffState.FinalChase:
                agent.enabled = false;
                pendingPortal = null;
                if (Vector3.Distance(transform.position, player.position) > huntRewarpDistance) PlaceBehindPlayer();
                break;
        }
    }

    void TickState()
    {
        switch (currentState)
        {
            case StaffState.Chase:
                agent.SetDestination(player.position);
                break;
            case StaffState.Patrol:
                if (Arrived()) PickPatrolPoint();
                break;
            case StaffState.FollowPortal:
                if (Arrived()) WarpToRandomDestination();
                break;
            case StaffState.FinalChase:
                if (Vector3.Distance(transform.position, player.position) > huntRewarpDistance) PlaceBehindPlayer();
                transform.position = Vector3.MoveTowards(transform.position, player.position, huntSpeed * Time.deltaTime);
                Vector3 look = player.position - transform.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(look);
                break;
        }
    }

    void PickPatrolPoint()
    {
        Vector3 random = patrolCenter + Random.insideUnitSphere * patrolRadius;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
    }

    void WarpToRandomDestination()
    {
        Portal[] list = pendingPortal.Destinations;
        Vector3 target = list[Random.Range(0, list.Length)].ArrivalPoint.position;
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            agent.Warp(hit.position);
        pendingPortal = null;
    }

    void PlaceBehindPlayer()
    {
        transform.position = player.position - player.forward * behindDistance;
    }

}
