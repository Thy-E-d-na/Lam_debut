using UnityEngine;

public class GameStateSound : MonoBehaviour
{
    [SerializeField] private SoundData timeUpSound;       // work time is over (enter DaySummary)
    [SerializeField] private SoundData shopEnterSound;    // arriving in the shop
    [SerializeField] private float shopEnterDelay = 1.5f; // wait for the fade before the shop sound

    private void Start()
    {
        GameMngt.gmInstance.OnGameStateChanged += HandleState;
    }

    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnGameStateChanged -= HandleState;
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.DaySummary && timeUpSound != null) SoundMngt.Play(timeUpSound); // NEW
        if (state == GameState.Shop) Invoke(nameof(PlayShopEnter), shopEnterDelay);
    }

    private void PlayShopEnter()
    {
        if (GameMngt.gmInstance.currentState == GameState.Shop && shopEnterSound != null)
            SoundMngt.Play(shopEnterSound);
    }
}
