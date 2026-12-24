using System;
using UnityEngine;

public class cursorMove : MonoBehaviour
{
    private Animator _anim;
    bool endorse = false;
    Vector3 screenPos, mousePos;
    [SerializeField] private GameObject endorseStamp;

    [Header("Sound")]
    [SerializeField] private SoundData pressSound; // right when clicking (lift the stamp)
    [SerializeField] private SoundData stampSound; // stamp hits the paper (mark appears)

    public event Action OnStamped; // fired once the stamp mark is on the paper

    private void Start()
    {
        _anim = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    private void Update()
    {
        Move();
        if (!endorse && Input.GetMouseButtonDown(0))
        {
            _anim.SetTrigger("Stamp");
            endorse = true;
            if (pressSound != null) SoundMngt.Play(pressSound);
        }
    }

    void Move()
    {
        screenPos = Input.mousePosition;
        screenPos.z = -Camera.main.transform.position.z;
        mousePos = Camera.main.ScreenToWorldPoint(screenPos);
        transform.position = mousePos;
    }

    // Called by the animation event when the stamp hits the paper
    public void Stamp()
    {
        var pos = new Vector3(-0.5f, 0.5f, 1f);
        Instantiate(endorseStamp, transform.position + pos, Quaternion.identity);
        if (stampSound != null) SoundMngt.Play(stampSound);
        OnStamped?.Invoke();
    }
}
