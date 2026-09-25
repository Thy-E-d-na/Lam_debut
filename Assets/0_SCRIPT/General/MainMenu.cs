using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private GameObject loadingBtn;
    private void Start()
    {
        loadingBtn = GameObject.Find("MenuCanvas/MenuOptions/continueBtn");
        
    }
    public void NewGame()
    {
        SceneManager.LoadScene(1);
    }
    public void ExitGame()
    {
        Debug.Log("Exit");
        //Application.Quit();
    }
    void Update()
    {
        //TODO: check if there are save file and enable load button
        //loadingBtn.SetActive(true);
    }
    public void LoadGame()
    {

    }
}
