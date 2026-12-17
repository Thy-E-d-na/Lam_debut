using UnityEngine;

public class FlowTeleporter : MonoBehaviour
{
    [SerializeField] private Transform shopSpawn;
    [SerializeField] private Transform bedroomSpawn;
    [SerializeField] private float dayFlowFadeTime = 1f;
    [SerializeField] private float dayFlowHoldTime = 1.5f;
    private PlayerTeleporter tele;
    private void Start()
    {
        tele = GetComponent<PlayerTeleporter>();
        GameMngt.gmInstance.OnGameStateChanged += HandleChanged;
    }
    private void HandleChanged(GameState state)
    {
        if(state == GameState.Shop)
        {
            tele.TeleportTo(shopSpawn, dayFlowFadeTime, dayFlowHoldTime);
        }
        if(state == GameState.Bedroom)
        {
            tele.TeleportTo(bedroomSpawn, dayFlowFadeTime, dayFlowHoldTime);
        }
    }
    private void OnDestroy()
    {
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.OnGameStateChanged -= HandleChanged;
    }
}
