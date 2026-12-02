using UnityEngine;

public class InventoryHUD : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slots;
    [SerializeField] private GameObject pnl;
    Room1Controller room1;

    private void Start()
    {
        pnl.SetActive(true);
        CoreMngt.CoreInstance.OnInventoryChanged += RefreshAll;
        GameMngt.gmInstance.OnGameStateChanged += pnlToggle;
        room1 = FindAnyObjectByType<Room1Controller>();
        RefreshAll();
    }
    private void Update()
    {

        var gm = GameMngt.gmInstance;
        if (gm.currentState == GameState.DaySummary || gm.IsInteractMenuOpen || gm.IsPaused) return;
        for (int i = 0; i < slots.Length; i++)
        {
            if (!Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;

            CoreMngt core = CoreMngt.CoreInstance;
            if (core.GetSlot(i) == null)
            {
                if (!room1.isFishingSessionActive) core.RestoreRod(i);
            }
            else core.UseSlot(i);          
            return;
        }
    }
    private void RefreshAll()
    {
        var core = CoreMngt.CoreInstance;
        for (int i = 0; i < slots.Length; i++)
        {
            ItemData item = i < core.InventorySize ? core.GetSlot(i) : null;
            if (item != null) slots[i].SetItem(item);
            else slots[i].Clear();
        }
    }
    private void pnlToggle(GameState state)
    {
        pnl.SetActive(state != GameState.DaySummary);
    }
    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
            CoreMngt.CoreInstance.OnInventoryChanged -= RefreshAll;
        if (GameMngt.gmInstance != null)
            GameMngt.gmInstance.OnGameStateChanged -= pnlToggle;
    }
}
