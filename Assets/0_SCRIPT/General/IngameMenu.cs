using UnityEngine;
using UnityEngine.SceneManagement;

public class IngameMenu : MonoBehaviour
{
  public void BackToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
