using UnityEngine;
using UnityEngine.InputSystem;

public class basicMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float rotateSpeed = 10f;

    public CharacterController _charCtrl;

    private InputAction moveInput;


    private float gravity = 9.81f;


    private void Awake()
    {
        _charCtrl = GetComponent<CharacterController>();
        moveInput = InputSystem.actions["Move"];
    }
    private void Update()
    {
        if (_charCtrl.isGrounded)
        {
            Move();
        }
        else
        {
            _charCtrl.Move(Vector3.down * gravity * Time.deltaTime);
        }
     
    }
    void Move()
    {
        var input = moveInput.ReadValue<Vector2>();
        var direction = (Vector3.right * input.x + Vector3.forward * input.y).normalized;
        _charCtrl.Move(direction * walkSpeed * Time.deltaTime);
        if(direction != Vector3.zero)
        {
            var targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }
    
}
