using UnityEngine;

public class InventoryHUD : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slots;
    [SerializeField] private GameObject pnl;
    private Room1Controller room1;

    private void Start()
    {
        CoreMngt.CoreInstance.OnInventoryChanged += RefreshAll;
        GameMngt.gmInstance.OnGameStateChanged += HandleStateChanged;
        if (DialogueMngt.DiaInstance != null)
            DialogueMngt.DiaInstance.OnDialogueChanged += HandleDialogueChanged;

        room1 = FindAnyObjectByType<Room1Controller>();
        RefreshAll();
        RefreshVisibility();
    }

    private void Update()
    {
        var gm = GameMngt.gmInstance;
        if (gm.currentState == GameState.DaySummary || gm.IsInteractMenuOpen || gm.IsPaused || InDialogue()) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (!Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;

            CoreMngt core = CoreMngt.CoreInstance;
            if (core.GetSlot(i) == null)
            {
                bool fishing = room1 != null && room1.isFishingSessionActive;
                if (!fishing) core.RestoreRod(i);
            }
            else core.UseSlot(i);
            return;
        }
    }

    private bool InDialogue()
    {
        return DialogueMngt.DiaInstance != null && DialogueMngt.DiaInstance.isInDialogue;
    }

    private void HandleStateChanged(GameState state) => RefreshVisibility();
    private void HandleDialogueChanged(bool inDialogue) => RefreshVisibility();

    // the only place that decides whether the hotbar is shown
    private void RefreshVisibility()
    {
        bool visible = GameMngt.gmInstance.currentState != GameState.DaySummary && !InDialogue();
        pnl.SetActive(visible);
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

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
            CoreMngt.CoreInstance.OnInventoryChanged -= RefreshAll;
        if (GameMngt.gmInstance != null)
            GameMngt.gmInstance.OnGameStateChanged -= HandleStateChanged;
        if (DialogueMngt.DiaInstance != null)
            DialogueMngt.DiaInstance.OnDialogueChanged -= HandleDialogueChanged;
    }
}
