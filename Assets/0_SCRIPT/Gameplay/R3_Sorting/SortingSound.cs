using UnityEngine;
using System.Collections.Generic;
public class SortingSound : MonoBehaviour
{
    [Header("Scale & throw")]
    [SerializeField] private SoundData weighSound;      // Enter: soul goes onto the scale
    [SerializeField] private SoundData aimLoopSound;    // loops while moving the reticle
    [SerializeField] private SoundGroup soulVoices;     // one random soul voice per throw

    [Header("Gates")]
    [SerializeField] private Gate[] gates;              // drag the 3 gates from the Hierarchy
    [SerializeField] private SoundData basketSound;     // soul lands in a basket
    [SerializeField] private SoundData clearStartSound; // gate full, magic circle starts
    [SerializeField] private SoundData clearedSound;    // gate cleared, souls rise

    private Room3Controller room3;
    private SoulThrower thrower;
    private SortingAimController aim;
    private AudioSource aimSource; // own AudioSource so the aim sound can loop and pause

    private void Start()
    {
        room3 = FindAnyObjectByType<Room3Controller>();
        thrower = FindAnyObjectByType<SoulThrower>();
        aim = FindAnyObjectByType<SortingAimController>();

        room3.OnWeigh += PlayWeigh;
        thrower.OnSoulThrown += PlayThrow;
        foreach (Gate g in gates)
        {
            g.OnSoulPlaced += PlayBasket;
            g.OnClearStarted += PlayClearStart;
            g.OnCleared += PlayCleared;
        }

        SetupAimLoop();
    }

    private void SetupAimLoop()
    {
        aimSource = gameObject.AddComponent<AudioSource>();
        aimSource.playOnAwake = false;
        aimSource.loop = true;
        aimSource.spatialBlend = 0f;
        if (aimLoopSound == null || aimLoopSound.Clip == null) return;

        aimSource.clip = aimLoopSound.Clip;
        aimSource.volume = aimLoopSound.Volume;
        aimSource.outputAudioMixerGroup = SoundMngt.GetMixerGroup(aimLoopSound.Category);
        aimSource.Play();
        aimSource.Pause(); // start paused, then only Pause / UnPause
    }

    private void Update()
    {
        if (aimSource == null || aimSource.clip == null) return;

        bool shouldPlay = aim != null && aim.IsAdjusting && Time.timeScale > 0f;

        if (shouldPlay && !aimSource.isPlaying) aimSource.UnPause();
        else if (!shouldPlay && aimSource.isPlaying) aimSource.Pause();
    }

    private void OnDestroy()
    {
        if (room3 != null) room3.OnWeigh -= PlayWeigh;
        if (thrower != null) thrower.OnSoulThrown -= PlayThrow;
        foreach (Gate g in gates)
        {
            if (g == null) continue;
            g.OnSoulPlaced -= PlayBasket;
            g.OnClearStarted -= PlayClearStart;
            g.OnCleared -= PlayCleared;
        }
    }

    private void PlayWeigh() => PlayIfSet(weighSound);
    private void PlayBasket(GateType gate) => PlayIfSet(basketSound);
    private void PlayClearStart(GateType gate) => PlayIfSet(clearStartSound);
    private void PlayCleared(GateType gate, List<SortedSoul> souls, bool overflow) => PlayIfSet(clearedSound);

    private void PlayThrow(SoulData soul)
    {
        if (soulVoices != null) SoundMngt.Play(soulVoices);
    }

    // Empty slot = no sound, no error.
    private void PlayIfSet(SoundData sound)
    {
        if (sound != null) SoundMngt.Play(sound);
    }
}
