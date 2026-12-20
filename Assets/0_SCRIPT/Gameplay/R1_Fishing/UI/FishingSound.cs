using UnityEngine;

public class FishingSound : MonoBehaviour
{
    [Header("Casting")]
    [SerializeField] private SoundData aimLoopSound;
    [SerializeField] private SoundData castSound;         // rod swing
    [SerializeField] private SoundData splashSound;       // bait hits the water

    [Header("Crisis")]
    [SerializeField] private SoundData arrowCorrectSound; // correct arrow key
    [SerializeField] private SoundData arrowWrongSound;   // wrong arrow key
    [SerializeField] private SoundData CrisisPass;     // round passed
    [SerializeField] private SoundData CrisisFail;     // round failed
    [SerializeField] private SoundData catchSound;        // soul caught
    [SerializeField] private SoundData rodBreakSound;
    private Room1Controller room1;
    private BaitCaster baitCaster;
    private CrisisSequence crisis;
    private FishingAimController aim;
    private AudioSource aimSource;

    private void Start()
    {
        room1 = FindAnyObjectByType<Room1Controller>();
        baitCaster = GetComponent<BaitCaster>();
        aim = FindAnyObjectByType<FishingAimController>();
        crisis = GetComponent<CrisisSequence>();

        room1.OnCastStart += PlayCast;
        baitCaster.OnBaitLand += PlaySplash;
        crisis.OnArrowCorrect += PlayArrowCorrect;
        crisis.OnArrowWrong += PlayArrowWrong;
        crisis.OnReelPass += PlayReelPass;
        crisis.OnReelFail += PlayReelFail;
        crisis.OnCatch += PlayCatch;
        crisis.OnRodBroken += PlayRodBreak;
        SetupAimLoop();
    }
    private void Update()
    {
        if (aimSource == null || aimSource.clip == null) return;

        // Play only while adjusting the reticle, and never while the game is paused (Esc menu).
        bool shouldPlay = aim != null && aim.IsAdjusting && Time.timeScale > 0f;

        if (shouldPlay && !aimSource.isPlaying) aimSource.UnPause();
        else if (!shouldPlay && aimSource.isPlaying) aimSource.Pause();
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
        aimSource.Pause(); // start in "paused" state, so later we only Pause / UnPause
    }

    private void OnDestroy()
    {
        if (room1 != null) room1.OnCastStart -= PlayCast;
        if (baitCaster != null) baitCaster.OnBaitLand -= PlaySplash;
        if (crisis != null)
        {
            crisis.OnArrowCorrect -= PlayArrowCorrect;
            crisis.OnArrowWrong -= PlayArrowWrong;
            crisis.OnReelPass -= PlayReelPass;
            crisis.OnReelFail -= PlayReelFail;
            crisis.OnCatch -= PlayCatch;
            crisis.OnRodBroken -= PlayRodBreak;
        }
    }


    private void PlayRodBreak() => PlayIfSet(rodBreakSound);
    private void PlayCast() => PlayIfSet(castSound);
    private void PlaySplash(Vector3 point) => PlayIfSet(splashSound);
    private void PlayArrowCorrect(KeyCode key) => PlayIfSet(arrowCorrectSound);
    private void PlayArrowWrong() => PlayIfSet(arrowWrongSound);
    private void PlayReelPass() => PlayIfSet(CrisisPass);
    private void PlayReelFail() => PlayIfSet(CrisisFail);
    private void PlayCatch() => PlayIfSet(catchSound);

    // Empty slot = no sound, no error. Lets you add cues one by one.
    private void PlayIfSet(SoundData sound)
    {
        if (sound != null) SoundMngt.Play(sound);
    }
}
