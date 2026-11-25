using UnityEngine;

public class CursorController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameMngt.gmInstance.OnGameStateChanged += Apply;
        Apply(GameMngt.gmInstance.currentState);
        GameMngt.gmInstance.OnPauseChanged += _  => Apply(GameMngt.gmInstance.currentState);
        GameMngt.gmInstance.OnInteractMenuChanged += HandleInteractMenu;
    }
    private void HandleInteractMenu(bool open)
    {
        Apply(GameMngt.gmInstance.currentState);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void Apply(GameState state)
    {
        bool showCursor = state == GameState.DaySummary || GameMngt.gmInstance.IsPaused || GameMngt.gmInstance.IsInteractMenuOpen;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }
    private void OnDestroy()
    {
        GameMngt.gmInstance.OnGameStateChanged -= Apply;
        GameMngt.gmInstance.OnInteractMenuChanged -= HandleInteractMenu;
    }
}
