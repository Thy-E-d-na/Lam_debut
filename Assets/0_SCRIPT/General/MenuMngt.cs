using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMngt : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject uiCanvas;
    [SerializeField] private int menuSceneIndex = 0;
    [SerializeField] private GameObject saveButton;
    [SerializeField] private GameObject savedLabel;
    [SerializeField] private GameObject settingPnl;
    [SerializeField] private float savedLabelTime = 1.5f;
    private float savedLabelTimer;
    private bool isMenuOpen;

    private InteractCheck interact;
    private PlayerTeleporter teleporter;

    private bool CanOpenMenu()
    {
        var gm = GameMngt.gmInstance;
        return gm.currentState != GameState.Shop && !gm.IsInteractMenuOpen;
    }
    private void Start()
    {
        menuCanvas.SetActive(false);
        uiCanvas.SetActive(true);
        interact = FindAnyObjectByType<InteractCheck>();
        teleporter = FindAnyObjectByType<PlayerTeleporter>();
    }

    private void Update()
    {
        if (savedLabelTimer > 0f)
        {
            savedLabelTimer -= Time.unscaledDeltaTime;
            if (savedLabelTimer <= 0f) savedLabel.SetActive(false);
        }
        if (TutorialState.IsOpen) return;
        if (!isMenuOpen && Input.GetKeyDown(KeyCode.Escape) && CanOpenMenu()) OpenMenu();


    }
    private bool CanSave
    {
        get
        {
            GameMngt gm = GameMngt.gmInstance;
            bool rightState = gm.currentState == GameState.Working || gm.currentState == GameState.Bedroom;
            bool busy = (interact != null && interact.IsBusy)
                     || (teleporter != null && teleporter.IsTeleporting)
                     || gm.IsChangingDay
                     || CoreMngt.CoreInstance.FinalPending;
            return rightState && !busy;
        }
    }

    private void OpenMenu()
    {
        uiCanvas.SetActive(false);
        menuCanvas.SetActive(true);
        saveButton.SetActive(CanSave);
        savedLabel.SetActive(false);
        isMenuOpen = true;
        GameMngt.gmInstance.SetPaused(true);
    }

    public void Resume()
    {
        uiCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        savedLabel.SetActive(false);
        settingPnl.SetActive(false);
        isMenuOpen = false;
        GameMngt.gmInstance.SetPaused(false);
    }

    public void BackToMenu()
    {
        GameMngt.gmInstance.SetPaused(false);
        SceneManager.LoadScene(menuSceneIndex);
    }
    public void SaveGame()
    {
        if (!CanSave || SaveMngt.SaveInstance == null) return;

        SaveMngt.SaveInstance.SaveProgress();
        savedLabel.SetActive(true);
        savedLabelTimer = savedLabelTime;
    }
    public void Exit()
    {
        Application.Quit();
    }
}
