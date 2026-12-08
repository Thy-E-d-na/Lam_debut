using UnityEngine;

public class GameStateSound : MonoBehaviour
{
    [SerializeField] private SoundData shopEnterSound;
    [SerializeField] private float shopEnterDelay = 1f;
    private void Start()
    {
        GameMngt.gmInstance.OnGameStateChanged += HandleChanged;
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null)
            GameMngt.gmInstance.OnGameStateChanged -= HandleChanged;
    }
    void HandleChanged(GameState state)
    {
        if (state == GameState.Shop)
        {
            Invoke(nameof(PlayShopEnter), shopEnterDelay);
        }
    }
    private void PlayShopEnter()
    {
        if(GameMngt.gmInstance.currentState == GameState.Shop)
        SoundMngt.Play(shopEnterSound);
    }
}
