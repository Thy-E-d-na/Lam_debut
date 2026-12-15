using UnityEngine;

public class LoadGame : MonoBehaviour
{
    void Start()
    {
        bool hasRun = SaveMngt.SaveInstance != null && SaveMngt.SaveInstance.HasRun;
        gameObject.SetActive(hasRun);
    }

    public void Continue()
    {
        GameMngt.gmInstance.ContinueGame();
    }
}
