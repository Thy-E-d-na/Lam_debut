using UnityEngine;
using UnityEngine.InputSystem;

public class basicMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private float jumpForce = 2f;

    public CharacterController _charCtrl;

    private InputAction moveInput;

    public InputActionReference jumpInput;

    private float gravity = -9.81f;

    private Vector3 velocity;
   
    WaveMngt waveMngt;

    private void Awake()
    {
        _charCtrl = GetComponent<CharacterController>();
        moveInput = InputSystem.actions["Move"];

    }
    private void Start()
    {
        waveMngt = FindAnyObjectByType<WaveMngt>();
    }
    private void Update()
    {
        Move();
        if (transform.position.y < waveMngt.waterSurface.transform.position.y)
            transform.position = new Vector3(630, 120, 80); // Reset player position to the origin
    }
   

    void Move()
    {
        var input = moveInput.ReadValue<Vector2>();
        velocity.y += gravity * Time.deltaTime;
        //if (velocity.y < -2f)
        //{
        //    velocity.y = -2f;
        //}
        if (_charCtrl.isGrounded && jumpInput.action.WasPressedThisFrame())
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
        var rotateDirection = (transform.right * input.x).normalized;

        if (rotateDirection != Vector3.zero)
        {
            var targetRotation = Quaternion.LookRotation(rotateDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }

        var move = (transform.forward * input.y * walkSpeed + velocity) * Time.deltaTime;
        _charCtrl.Move(move);
    }


    //private void Update()
    //{
    //    var input = moveInput.ReadValue<Vector2>();
    //    Rotate(input);
    //    Move(input);
    //}
    //void Rotate(Vector2 input)
    //{
    //    var direction = (transform.right * input.x).normalized;
    //    if (direction != Vector3.zero)
    //    {
    //        var targetRotation = Quaternion.LookRotation(direction);
    //        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    //    }

    //}
    //void Move(Vector2 input)
    //{
    //    velocity.y += gravity * Time.deltaTime;
    //    //if (velocity.y < -2f)
    //    //{
    //    //    velocity.y = -2f;
    //    //}
    //    if (_charCtrl.isGrounded && jumpInput.action.WasPressedThisFrame())
    //    {
    //        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    //    }


    //    var move = (transform.forward * input.y * walkSpeed + velocity) * Time.deltaTime;
    //    _charCtrl.Move(move);
}

    #region with Rigidbody
    //void Move()
    //{
    //    var input = moveInput.ReadValue<Vector2>();
    //    var direction = (transform.right * input.x + transform.forward * input.y).normalized;
    //    if (direction != Vector3.zero)
    //    {
    //        var targetRotation = Quaternion.LookRotation(direction);
    //        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    //    }
    //    if (jumpInput.action.WasPressedThisFrame())
    //        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

    //    transform.Translate(transform.forward * input.y * walkSpeed * Time.deltaTime, Space.World);
    //}
    #endregion


