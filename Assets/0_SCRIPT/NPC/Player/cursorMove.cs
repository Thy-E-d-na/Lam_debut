using UnityEngine;
using UnityEngine.SceneManagement;

public class cursorMove : MonoBehaviour
{
    private Animator _anim;
    bool endorse = false;
    Vector3 screenPos, mousePos;
    [SerializeField] private GameObject endorseStamp;
    [SerializeField] private GameObject nextBtn;

    [Header("Sound")]
    [SerializeField] private SoundData pressSound; // NEW: optional, right when clicking (lift the stamp)
    [SerializeField] private SoundData stampSound; // NEW: stamp hits the paper (mark appears)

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
            if (Input.GetMouseButtonDown(0))
            {
                _anim.SetTrigger("Stamp");
                endorse = true;
                if (pressSound != null) SoundMngt.Play(pressSound); // NEW
                if (Input.GetMouseButtonDown(0))
                {
                    _anim.SetTrigger("Stamp");
                    endorse = true;
                    if (pressSound != null) SoundMngt.Play(pressSound);
                }
            }
        }
        if (endorse)
        {
            nextBtn.SetActive(true);
        }
    }

    void Move()
    {
        screenPos = Input.mousePosition;
        screenPos.z = -Camera.main.transform.position.z;
        mousePos = Camera.main.ScreenToWorldPoint(screenPos);
        transform.position = mousePos;
    }

   public void Stamp()
    {
        var pos = new Vector3(-0.5f, 0.5f, 1f);
        Instantiate(endorseStamp, transform.position + pos, Quaternion.identity);
        if (stampSound != null) SoundMngt.Play(stampSound);
    }

    public void Go()
    {
        SceneManager.LoadScene(2);
    }
}
