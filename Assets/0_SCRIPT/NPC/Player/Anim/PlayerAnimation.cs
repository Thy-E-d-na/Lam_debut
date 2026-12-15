using UnityEngine;
public enum PlayerAnim 
{
    Idle, 
    Forward, 
    Backward, 
    TurnLeft, 
    TurnRight,
    FishingIdle,
    Cast,
    Reel,
    PlaceSoul,
    Jump,
    IdleUnderwater,
    Swim,
}
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Animator anim;
    [SerializeField] float walkThreshold = 0.1f;
    [SerializeField] float turnThreshold = 10f;
    [SerializeField] float defaultFade = 0.15f;
    CharacterController controller;
    [SerializeField] float airDelay = 0.1f;
    float airTime;
    PlayerAnim current = PlayerAnim.Idle;
    float lastYaw;
    bool oneShotLock;
    Room1Controller room1;
    Room3Controller room3;
    BubbleBarrier barrier;
    private CrisisSequence crisis;
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        lastYaw = transform.eulerAngles.y;
        barrier = GetComponent<BubbleBarrier>();
    }
    private void Start()
    {
        if ((room1 = FindAnyObjectByType<Room1Controller>()) != null) room1.OnCastStart += HandleCastStart;
        if ((room3 = FindAnyObjectByType<Room3Controller>()) != null) room3.OnWeigh += HandleWeigh;
        if ((crisis = FindAnyObjectByType<CrisisSequence>()) != null)
        {

            crisis.OnCrisisStart += HandleCrisisStart;
            crisis.OnCrisisEnd += HandleCrisisEnd;
        }
        
    }

    void HandleCastStart() => Play(PlayerAnim.Cast);
    void HandleCrisisStart() => Play(PlayerAnim.Reel);
    void HandleCrisisEnd() => Play(PlayerAnim.FishingIdle);

    public void Play(PlayerAnim a, float fade = -1f)
    {
        if(a == current) return;
        if(fade < 0f) fade = defaultFade;
        current = a;
        anim.CrossFadeInFixedTime(a.ToString(), fade);
    }

    void Update()
    {
        Vector3 velo = controller.velocity;
        velo.y = 0f;
        float turnSpeed = Mathf.DeltaAngle(lastYaw, transform.eulerAngles.y) / Time.deltaTime;
        lastYaw = transform.eulerAngles.y;
        if (controller.isGrounded) airTime = 0f;
        else airTime += Time.deltaTime;
        float forward = Vector3.Dot(velo, transform.forward);
        if (oneShotLock)
        {
            var info = anim.GetCurrentAnimatorStateInfo(0);
            bool finished = !anim.IsInTransition(0) && info.IsName(current.ToString()) && info.normalizedTime >= 1f;
            bool moving = Mathf.Abs(forward) > walkThreshold;
            if (finished || moving) oneShotLock = false;
            else return;
        }
        if (room1 != null && room1.isFishingSessionActive)
        {
            if (room1.currentPhase == FishingPhase.Ready || room1.currentPhase == FishingPhase.Aiming)
                Play(PlayerAnim.FishingIdle);
            return;
        }
        if (airTime > airDelay)
        {
            Play(PlayerAnim.Jump);
            return;
        }
        bool inBubble = barrier != null && barrier.IsProtected;
        if (inBubble)
        {
            if (Mathf.Abs(forward) > walkThreshold) Play(PlayerAnim.Swim);
            else Play(PlayerAnim.IdleUnderwater);
            return;
        }
        if (forward > walkThreshold)
        {
            Play(PlayerAnim.Forward);
        }
        else if (forward < -walkThreshold) Play(PlayerAnim.Backward);
        else if (turnSpeed > turnThreshold) Play(PlayerAnim.TurnRight);
        else if (turnSpeed < -turnThreshold) Play(PlayerAnim.TurnLeft);
        else
        {
            Play(PlayerAnim.Idle);
        }
    }
    void HandleWeigh()
    {
        Play(PlayerAnim.PlaceSoul); 
        oneShotLock = true;
    }
    private void OnDestroy()
    {
        if (room1 != null) room1.OnCastStart -= HandleCastStart;
        if (room3 != null) room3.OnWeigh -= HandleWeigh;
        if (crisis != null) 
        {
            crisis.OnCrisisStart -= HandleCrisisStart;
            crisis.OnCrisisEnd -= HandleCrisisEnd;
        }
        
    }
}
