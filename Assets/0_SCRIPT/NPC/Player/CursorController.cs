using UnityEngine;

public class CursorController : MonoBehaviour
{
    private PortalMenuUI portalMenu;
    [SerializeField] private Texture2D cursorTexture;
    [SerializeField] private Vector2 hotspot;
    void Start()
    {
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
        portalMenu = FindAnyObjectByType<PortalMenuUI>();

    }
    private void Update()
    {
        var gm = GameMngt.gmInstance;
        bool show = gm.currentState == GameState.DaySummary 
                    || gm.IsInteractMenuOpen
                    || gm.IsPaused
                    || (portalMenu != null && portalMenu.IsOpen);
        Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = show;
    }
    
   
}
