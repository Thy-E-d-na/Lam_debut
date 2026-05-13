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
    private int end1Progress = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
       
    }

    // Update is called once per frame
    void Update()
    {
        end1Progress = shiftMngt.currentDay;
        if(end1Progress == 5)
        {
            end1();
        }
    }

    public void sceneChange()
    {
        SceneManager.LoadScene("GameWorld");
    }

    void end1()
    {
        
    }
}


