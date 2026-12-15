using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class StaffSound : MonoBehaviour
{
    [SerializeField] private SoundData appearSound;       // staff appears, the chase begins
    [SerializeField] private SoundData chaseLoop;         // loops while the staff moves
    [SerializeField] private float moveThreshold = 0.2f;  // speed below this counts as standing still

    private NavMeshAgent agent;
    private AudioSource source;

    private void OnEnable()
    {
        if (Time.timeSinceLevelLoad < 0.1f) return; // staff already on when the scene loads: no sting
        if (appearSound != null) SoundMngt.Play(appearSound);
    }

    private void Start()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        source = GetComponent<AudioSource>();
        if (chaseLoop == null || chaseLoop.Clip == null) return;

        source.clip = chaseLoop.Clip;
        source.volume = chaseLoop.Volume;
        source.loop = true;
        source.outputAudioMixerGroup = SoundMngt.GetMixerGroup(chaseLoop.Category);
        source.Play();
        source.Pause(); // start paused, then only Pause / UnPause
    }

    private void Update()
    {
        if (source == null || source.clip == null || agent == null) return;

        bool moving = agent.enabled
                      && agent.velocity.magnitude > moveThreshold
                      && Time.timeScale > 0f;

        if (moving && !source.isPlaying) source.UnPause();
        else if (!moving && source.isPlaying) source.Pause();
    }
}