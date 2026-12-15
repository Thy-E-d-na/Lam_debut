using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject loadGameBtn;

    private void Start()
    {
        bool hasRun = SaveMngt.SaveInstance != null && SaveMngt.SaveInstance.HasRun;
        loadGameBtn.SetActive(hasRun);
    }

    public void NewGame()
    {
        GameMngt.gmInstance.StartNewGame();
    }

    public void LoadGame()
    {
        GameMngt.gmInstance.ContinueGame();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
