using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)] // runs after InteractCheck, so the E that closes the book does not reopen it
public class TutorialReader : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject[] pages;

    private int index;
    private bool isOpen;
    private int openedFrame;

    private void Awake() => panel.SetActive(false);

    public void Open()
    {
        if (isOpen || TutorialState.IsOpen || pages.Length == 0) return;
        isOpen = true;
        TutorialState.IsOpen = true;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        ShowPage(0);
        GameMngt.gmInstance.SetPaused(true);
    }

    private void Update()
    {
        if (!isOpen)
        {
            // Q opens the guide from anywhere in Gameplay
            if (Input.GetKeyDown(KeyCode.Q) && CanOpenByKey()) Open();
            return;
        }
        if (Time.frameCount == openedFrame) return;

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) ShowPage(index + 1);
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) ShowPage(index - 1);
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q)
            || Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    // Same rule as the Esc menu: not while paused or while the shop/portal menu is open
    private bool CanOpenByKey()
    {
        var gm = GameMngt.gmInstance;
        return gm != null
            && !gm.IsPaused
            && !gm.IsInteractMenuOpen
            && gm.currentState != GameState.DaySummary;
    }

    private void ShowPage(int i)
    {
        index = Mathf.Clamp(i, 0, pages.Length - 1);
        for (int p = 0; p < pages.Length; p++) pages[p].SetActive(p == index);
        //if (pageLabel != null) pageLabel.text = $"{index + 1} / {pages.Length}";
    }
    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        TutorialState.IsOpen = false;
        panel.SetActive(false);
        GameMngt.gmInstance.SetPaused(false);
    }

    private void OnDestroy()
    {
        if (!isOpen) return;
        TutorialState.IsOpen = false;
        if (GameMngt.gmInstance != null) GameMngt.gmInstance.SetPaused(false);
    }
}