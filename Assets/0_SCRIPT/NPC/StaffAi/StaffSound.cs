using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class StaffSound : MonoBehaviour
{
    [SerializeField] private SoundData appearSound;       // staff appears, the chase begins
    [SerializeField] private SoundData chaseLoop;         // loops while the staff moves
    [SerializeField] private float moveThreshold = 0.2f;  // speed below this counts as standing still
    private Vector3 lastPos;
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
        lastPos = transform.position;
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

        float speed = (transform.position - lastPos).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = transform.position;
        bool moving = speed > moveThreshold && Time.timeScale > 0f;
    }
}