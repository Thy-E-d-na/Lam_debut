using UnityEngine;

public class FinHotbar : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slots;

    private FinalEncounterController controller;
    private PortalMenuUI portalMenu;

    private void Start()
    {
        controller = FindAnyObjectByType<FinalEncounterController>();
        portalMenu = FindAnyObjectByType<PortalMenuUI>();
        controller.OnPhaseChanged += pnlToggle;
        CoreMngt.CoreInstance.OnInventoryChanged += RefreshAll;
        pnlToggle(controller.Phase);
        RefreshAll();
    }
    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
            CoreMngt.CoreInstance.OnInventoryChanged -= RefreshAll;
        if(controller != null)
            controller.OnPhaseChanged -= pnlToggle;
    }

    private void Update()
    {
        if (controller.Phase != FinalPhase.Escape) return;
        if (portalMenu != null && portalMenu.IsOpen) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (!Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;

            CoreMngt core = CoreMngt.CoreInstance;
            if (core.GetSlot(i) == null) core.RestoreRod(i);
            else core.UseSlot(i);
            break;

        }
    }
    private void RefreshAll()
    {
        CoreMngt core = CoreMngt.CoreInstance;
        for (int i = 0; i < slots.Length; i++)
        {
            ItemData item = i < core.InventorySize ? core.GetSlot(i) : null;
            if (item != null) slots[i].SetItem(item);
            else slots[i].Clear();
        }
    }
    [SerializeField] private GameObject pnl;
    private void pnlToggle(FinalPhase phase)
    {
        pnl.SetActive(phase == FinalPhase.Escape);
    }
}
