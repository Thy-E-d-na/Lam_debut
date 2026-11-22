using UnityEngine;

public class FlowTeleporter : MonoBehaviour
{
    [SerializeField] private Transform shopSpawn;
    [SerializeField] private Transform bedroomSpawn;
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
            tele.TeleportTo(shopSpawn);
        }
        if(state == GameState.Bedroom)
        {
            tele.TeleportTo(bedroomSpawn);
        }
    }
    private void OnDestroy()
    {
        GameMngt.gmInstance.OnGameStateChanged -= HandleChanged;
    }
}
