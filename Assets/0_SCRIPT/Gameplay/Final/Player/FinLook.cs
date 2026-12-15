using UnityEngine;
using UnityEngine.InputSystem;

public class FinLook : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float pitchLimit = 70f;
    [SerializeField] private bool invertY = false;

    private float pitch;

    private void Update()
    {
        var gm = GameMngt.gmInstance;
        if (gm != null && (gm.IsInteractMenuOpen || gm.IsPaused)) return;
        if (Mouse.current == null) return;

        float mouseY = Mouse.current.delta.ReadValue().y * sensitivity;
        pitch += invertY ? mouseY : -mouseY;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
