using UnityEngine;

public class MenuMngt : MonoBehaviour
{
    public static MenuMngt MenuInstance { get; set; }
    public GameObject menuCanvas;
    public GameObject uiCanvas;
    public bool isMenuOpen = true;
    private void Awake()
    {
        if (MenuInstance == null)
        {
            MenuInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isMenuOpen)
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
}
