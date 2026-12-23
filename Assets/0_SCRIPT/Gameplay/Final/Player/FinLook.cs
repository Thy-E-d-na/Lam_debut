using UnityEngine;
using UnityEngine.InputSystem;

public class FinLook : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float pitchSpeed = 60f; 
    [SerializeField] private float pitchLimit = 70f;

    private InputAction pitchAction;
    private float pitch;

    private void Start()
    {
        pitchAction = InputSystem.actions["Pitch"];
    }

    private void Update()
    {
        var gm = GameMngt.gmInstance;
        if (gm != null && (gm.IsInteractMenuOpen || gm.IsPaused)) return;

        float input = pitchAction.ReadValue<float>(); 
        pitch -= input * pitchSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
