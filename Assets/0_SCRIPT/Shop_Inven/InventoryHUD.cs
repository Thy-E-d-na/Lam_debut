using UnityEngine;

public class InventoryHUD : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slots;
    [SerializeField] private GameObject pnl;

    private void Start()
    {
        pnl.SetActive(true);
        CoreMngt.CoreInstance.OnInventoryChanged += RefreshAll;
        GameMngt.gmInstance.OnGameStateChanged += pnlToggle;
        RefreshAll();
    }
    private void Update()
    {

        var gm = GameMngt.gmInstance;
        for (int i = 0; i < slots.Length; i++)
        {
            if (!Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;

            if (gm.currentState == GameState.DaySummary || gm.IsInteractMenuOpen || gm.IsPaused) return;            
            CoreMngt.CoreInstance.UseSlot(i);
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
