using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class cursorMove : MonoBehaviour
{
    private Animator _anim;
    bool endorse = false;
    Vector3 screenPos, mousePos;
    [SerializeField] private GameObject endorseStamp;
    [SerializeField] private Button nextBtn;

    private void Start()
    {
        _anim = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }
    private void Update()
    {
        Move();
        if (!endorse)
        {
            if(Input.GetMouseButtonDown(0))
            {
                _anim.SetTrigger("Stamp"); 
                endorse = true;
                Invoke("Stamp",1f);
            }           
        }
        if (endorse)
        {
            nextBtn.gameObject.SetActive(true);
        }
    }
    void Move()
    {
        screenPos = Input.mousePosition;
        screenPos.z = -Camera.main.transform.position.z;
        mousePos = Camera.main.ScreenToWorldPoint(screenPos);
        transform.position = mousePos;
    }
    void Stamp()
    {
        var pos = new Vector3(-0.5f,0.5f,1f);
        Instantiate(endorseStamp, transform.position + pos, Quaternion.identity);
    }
    public void Go()
    {
        SceneManager.LoadScene(2);
    }
}
