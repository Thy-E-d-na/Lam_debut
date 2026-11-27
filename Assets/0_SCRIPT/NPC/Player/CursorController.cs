using UnityEngine;

public class CursorController : MonoBehaviour
{
    [SerializeField] private Texture2D cursorTexture;
    [SerializeField] private Vector2 hotspot;
    void Start()
    {
        GameMngt.gmInstance.OnGameStateChanged += Apply;
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
        Apply(GameMngt.gmInstance.currentState);
        GameMngt.gmInstance.OnPauseChanged += _  => Apply(GameMngt.gmInstance.currentState);
        GameMngt.gmInstance.OnInteractMenuChanged += HandleInteractMenu;
    }
    private void HandleInteractMenu(bool open)
    {
        Apply(GameMngt.gmInstance.currentState);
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
