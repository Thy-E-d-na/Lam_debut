using UnityEngine;

public class UnderwaterSound : MonoBehaviour
{
    [SerializeField] private SoundData underwaterLoop;      // looping underwater ambience
    [SerializeField] private float fadeSpeed = 2f;          // how fast the loop fades in / out
    [SerializeField] private bool muffleOtherSounds = true; // muffle everything else while underwater
    [SerializeField] private float muffleCutoff = 800f;     // lower = more muffled

    private Collider box;
    private Transform ear;               // the AudioListener's transform
    private AudioSource source;          // own AudioSource for the underwater loop
    private AudioLowPassFilter muffle;   // filter on the AudioListener object

    private void Start()
    {
        box = GetComponent<Collider>();
        AudioListener listener = FindAnyObjectByType<AudioListener>();
        if (listener != null) ear = listener.transform;

        SetupLoop();
        SetupMuffle();
    }

    private void SetupLoop()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        if (underwaterLoop == null || underwaterLoop.Clip == null) return;

        source.clip = underwaterLoop.Clip;
        source.outputAudioMixerGroup = SoundMngt.GetMixerGroup(underwaterLoop.Category);
        source.Play(); // always playing, only its volume changes
    }

    private void SetupMuffle()
    {
        if (!muffleOtherSounds || ear == null) return;

        muffle = ear.GetComponent<AudioLowPassFilter>();
        if (muffle == null) muffle = ear.gameObject.AddComponent<AudioLowPassFilter>();
        muffle.cutoffFrequency = muffleCutoff;
        muffle.enabled = false;
    }

    private void Update()
    {
        bool underwater = IsEarInside();

        if (muffle != null) muffle.enabled = underwater;

        if (source == null || source.clip == null) return;

        // Fade toward full volume underwater, toward 0 above water
        float target = underwater ? underwaterLoop.Volume : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * Time.deltaTime);

        // Esc menu: pause the loop
        if (Time.timeScale == 0f && source.isPlaying) source.Pause();
        else if (Time.timeScale > 0f && !source.isPlaying) source.UnPause();
    }

    private bool IsEarInside()
    {
        if (ear == null) return false;
        Vector3 p = ear.position;
        return (box.ClosestPoint(p) - p).sqrMagnitude < 0.0001f;
    }
}
