using UnityEngine;


[DefaultExecutionOrder(100)] // runs after InteractCheck and CrisisSequence, so the key that closes the panel is not used again
public class TutorialPopup : MonoBehaviour
{
    [SerializeField] private string id;            // unique, e.g. "Crisis"
    [SerializeField] private GameObject panel;     // tutorial image on the HUD canvas (NOT this object)
    [SerializeField] private GameObject reminderText; // shared line under every tutorial image (same object on all popups)
    [SerializeField] private bool showOnFirstMove; // basic controls: show when the player first moves
    [SerializeField] private float delay = 0.3f;

    private bool isOpen;
    private bool isWaiting;
    private int openedFrame;

    private void Awake()
    {
        if (panel == gameObject)
        {
            Debug.LogError($"[Tut] {name}: put TutorialPopup on a separate object, not on its own image.", this);
            return;
        }
        panel.SetActive(false); // hide the image when the scene loads
        HideReminder();
    }

    private void Start()
    {
        if (TutorialState.HasSeen(id))
        {
            Destroy(panel);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out basicMovement _)) Trigger();
    }

    public void Trigger() // also called from InteractCheck and CrisisSequence
    {
        if (isOpen || isWaiting) return;
        isWaiting = true;
        Invoke(nameof(Show), delay);
    }

    private void Show()
    {
        isWaiting = false;
        if (panel == null) { Destroy(gameObject); return; } // image already gone, never pause
        if (TutorialState.IsOpen) return;

        isOpen = true;
        TutorialState.IsOpen = true;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        if (reminderText != null) reminderText.SetActive(true);
        GameMngt.gmInstance.SetPaused(true);
    }

    private void Update()
    {
        if (!isOpen)
        {
            if (showOnFirstMove && !isWaiting && !GameMngt.gmInstance.IsPaused &&
                (Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f))
            {
                Trigger();
            }
            return;
        }

        if (Time.frameCount == openedFrame) return; // ignore the key press that opened the panel

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0))
        {
            Confirm();
        }
    }

    public void Confirm()
    {
        if (!isOpen) return;
        isOpen = false;
        TutorialState.IsOpen = false;
        TutorialState.MarkSeen(id);
        GameMngt.gmInstance.SetPaused(false);
        HideReminder();
        Destroy(panel);
        Destroy(gameObject);
    }

    private void HideReminder()
    {
        if (reminderText != null) reminderText.SetActive(false); // only hide, never destroy: other popups share it
    }

    private void OnDestroy()
    {
        if (!isOpen) return;
        TutorialState.IsOpen = false;
        HideReminder();
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.SetPaused(false); // never leave the game paused
    }

    [ContextMenu("Reset Seen")]
    private void ResetSeen() => TutorialState.ResetSeen(id);
}