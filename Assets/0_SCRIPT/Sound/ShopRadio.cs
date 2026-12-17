using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ShopRadio : MonoBehaviour
{
    [SerializeField] private SoundData[] dailyTracks; // 5 tracks, one per day

    private AudioSource source;
    private int playingDay = -1; // day whose track is playing now (-1 = none yet)

    private void Start()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        GameMngt.gmInstance.OnGameStateChanged += HandleState;
        UpdateTrack();
    }

    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnGameStateChanged -= HandleState;
    }

    private void HandleState(GameState state) => UpdateTrack();

    private void UpdateTrack()
    {
        int day = CoreMngt.CoreInstance.CurrentDay;
        if (day == playingDay) return; // same day: keep the song going
        playingDay = day;

        if (dailyTracks == null || dailyTracks.Length == 0) return;
        int index = Mathf.Clamp(day - 1, 0, dailyTracks.Length - 1);
        SoundData track = dailyTracks[index];

        if (track == null || track.Clip == null)
        {
            source.Stop();
            return;
        }

        source.clip = track.Clip;
        source.volume = track.Volume;
        source.outputAudioMixerGroup = SoundMngt.GetMixerGroup(track.Category);
        source.Play();
    }
}