using UnityEngine;

public class MenuMngt : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject uiCanvas; 
    private bool isMenuOpen;
    private void Start()
    {
        menuCanvas.SetActive(false);
        uiCanvas.SetActive(true);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isMenuOpen && GameMngt.gmInstance.currentState != GameState.Shop)
        {
           uiCanvas.SetActive(false);
           menuCanvas.SetActive(true);
            isMenuOpen = true;
            GameMngt.gmInstance.SetPaused(true);

        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isMenuOpen)
        {
            uiCanvas.SetActive(true);
            menuCanvas.SetActive(false);
            isMenuOpen = false;
            GameMngt.gmInstance.SetPaused(false);
        }
    }

    public void Exit()
    {
        Application.Quit();
    }
}
