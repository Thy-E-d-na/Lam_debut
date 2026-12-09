using UnityEngine;
// Footsteps: called by Animation Events on the walk clips (function name: PlaySound).
// Turn sound: loops by itself while the player turns in place.
// Must be on the same GameObject as the Animator.
public class PlayFootstep : MonoBehaviour
{
    [Header("Footsteps")]
    [SerializeField] private SoundGroup defaultSteps;    // ground outside every zone box
    [SerializeField] private LayerMask zoneLayer;        // layer of the zone trigger boxes
    [SerializeField] private float checkRadius = 0.3f;   // size of the check at the feet

    [Header("Turn")]
    [SerializeField] private SoundData turnLoopSound;    // loops while turning in place

    private AudioSource turnSource; // own AudioSource so the turn sound can loop and pause
    private IMovementState movement;
    private void Start()
    {
        movement = GetComponentInParent<IMovementState>();
        SetupTurnLoop();
    }

    private void SetupTurnLoop()
    {
        turnSource = gameObject.AddComponent<AudioSource>();
        turnSource.playOnAwake = false;
        turnSource.loop = true;
        turnSource.spatialBlend = 0f;
        if (turnLoopSound == null || turnLoopSound.Clip == null) return;

        turnSource.clip = turnLoopSound.Clip;
        turnSource.volume = turnLoopSound.Volume;
        turnSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(turnLoopSound.Category);
        turnSource.Play();
        turnSource.Pause(); // start paused, then only Pause / UnPause
    }

    private void Update()
    {
        if (turnSource == null || turnSource.clip == null) return;

        bool shouldPlay = movement != null && movement.IsTurning && Time.timeScale > 0f;

        if (shouldPlay && !turnSource.isPlaying) turnSource.UnPause();
        else if (!shouldPlay && turnSource.isPlaying) turnSource.Pause();
    }

    // Animation Event on the walk forward / walk back clips
    public void PlaySound()
    {
        SoundGroup steps = GetGroundSteps();
        if (steps != null) SoundMngt.Play(steps);
    }

    // Which ground are the feet on? The first zone box found decides, otherwise the default ground.
    private SoundGroup GetGroundSteps()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, checkRadius, zoneLayer, QueryTriggerInteraction.Collide);
        foreach (Collider hit in hits)
        {
            FootstepSurface surface = hit.GetComponent<FootstepSurface>();
            if (surface != null && surface.Steps != null) return surface.Steps;
        }
        return defaultSteps;
    }
}