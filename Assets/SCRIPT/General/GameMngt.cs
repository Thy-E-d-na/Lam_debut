using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMngt : MonoBehaviour
{
    public static GameMngt instance;
     void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("ShiftMngt")]

    public ShiftMngt shiftMngt = new ShiftMngt();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shiftMngt.startShift();
       
    }

    // Update is called once per frame
    void Update()
    {
        shiftMngt.timeLeft -= Time.deltaTime;
    }

    public void sceneChange()
    {
        SceneManager.LoadScene("GameWorld");
    }
}
