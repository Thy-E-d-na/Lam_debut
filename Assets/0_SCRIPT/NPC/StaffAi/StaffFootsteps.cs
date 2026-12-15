using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class StaffFootsteps : MonoBehaviour
{
    [SerializeField] private SoundData stepLoop;          // looping footsteps clip
    [SerializeField] private float moveThreshold = 0.2f;  // speed below this counts as standing still

    private NavMeshAgent agent;
    private AudioSource source;

    private void Start()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        source = GetComponent<AudioSource>();
        if (stepLoop == null || stepLoop.Clip == null) return;

        source.clip = stepLoop.Clip;
        source.volume = stepLoop.Volume;
        source.loop = true;
        source.outputAudioMixerGroup = SoundMngt.GetMixerGroup(stepLoop.Category);
        source.Play();
        source.Pause(); // start paused, then only Pause / UnPause
    }

    private void Update()
    {
        if (source.clip == null || agent == null) return;

        bool moving = agent.enabled
                      && agent.velocity.magnitude > moveThreshold
                      && Time.timeScale > 0f;

        if (moving && !source.isPlaying) source.UnPause();
        else if (!moving && source.isPlaying) source.Pause();
    }
}
