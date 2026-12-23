using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Normal,
    Move_Locked,
    Move_Rotate_Locked,
    Jump_Locked,
    Talking,
    Paused
}
[DefaultExecutionOrder(-10)]
public class basicMovement : MonoBehaviour, IMovementState
{
    public bool IsTurning { get; private set; }

    public PlayerState currentState { get; private set; } = PlayerState.Normal;

    private CharacterController charCtrl;
    private float gravity = -9.81f;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 2f;
    private float rotateForce = 4f;
    private InputAction moveAction;
    [SerializeField] private InputActionReference jumpAction;
    public float RotForce
    {
        get => rotateForce;
        set => rotateForce = value;
    }
    [SerializeField] private float maxLevitation = 5f;
    [SerializeField] private float levitation = 3f;

    public float Levitation
    {
        get => levitation;
        set => levitation = Mathf.Clamp(value, 0.1f, maxLevitation);
    }

    Vector3 velocity;
    bool blockMove, blockRotate, blockJump;
    private SpeedModifier speedMod;

    private void Start()
    {
        charCtrl = GetComponent<CharacterController>();
        moveAction = InputSystem.actions["Move"];
        SetState(PlayerState.Normal);
        speedMod = GetComponent<SpeedModifier>();

    }

    public void SetState(PlayerState state)
    {
        currentState = state;
        blockMove = currentState == PlayerState.Move_Locked || currentState == PlayerState.Talking || currentState == PlayerState.Move_Rotate_Locked;
        blockRotate = currentState == PlayerState.Talking || currentState == PlayerState.Move_Rotate_Locked;
        blockJump = currentState == PlayerState.Jump_Locked
         || currentState == PlayerState.Move_Locked
         || currentState == PlayerState.Move_Rotate_Locked
         || currentState == PlayerState.Talking;
    }
    private void Update() 
    {
        if (GameMngt.gmInstance.IsInteractMenuOpen)
        {
            IsTurning = false; // NEW: menu open = not turning
            return;
        }
        Move();      
       
    }

    void Move()
    {
        float mult = speedMod != null ? speedMod.Multiplier : 1f;
       
        var input = moveAction.ReadValue<Vector2>();
        if (charCtrl.isGrounded && velocity.y < 0f) velocity.y = -2f;
        float g = gravity * (maxLevitation / levitation);
        velocity.y += g * Time.deltaTime;
        var dir = blockMove ? Vector3.zero : (transform.forward * input.y);
        var rot = blockRotate ? Vector3.zero : (transform.right * input.x).normalized;

        IsTurning = rot != Vector3.zero && dir == Vector3.zero;

        if (!blockJump && charCtrl.isGrounded && jumpAction.action.WasPressedThisFrame())
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * g);
        }
        if (rot != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rot), rotateForce * Time.deltaTime);
        }
        charCtrl.Move((dir * speed * mult + velocity) * Time.deltaTime);
    }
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
#region obsolete
//[SerializeField] private float walkSpeed = 10f;
//[SerializeField] private float rotateSpeed = 10f;
//[SerializeField] private float jumpForce = 2f;

//public CharacterController _charCtrl;

//private InputAction moveInput;

//public InputActionReference jumpInput;

//private float gravity = -9.81f;

//private Vector3 velocity;

//WaveMngt waveMngt;

//private void Awake()
//{
//    _charCtrl = GetComponent<CharacterController>();
//    moveInput = InputSystem.actions["Move"];

//}
//private void Start()
//{
//    waveMngt = FindAnyObjectByType<WaveMngt>();
//}
//private void Update()
//{
//    Move();
//    if (transform.position.y < waveMngt.waterSurface.transform.position.y)
//        transform.position = new Vector3(630, 120, 80); // Reset player position to the origin
//}


//void Move()
//{
//    var input = moveInput.ReadValue<Vector2>();
//    velocity.y += gravity * Time.deltaTime;
//    //if (velocity.y < -2f)
//    //{
//    //    velocity.y = -2f;
//    //}
//    if (_charCtrl.isGrounded && jumpInput.action.WasPressedThisFrame())
//    {
//        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
//    }
//    var rotateDirection = (transform.right * input.x).normalized;

//    if (rotateDirection != Vector3.zero)
//    {
//        var targetRotation = Quaternion.LookRotation(rotateDirection);
//        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
//    }

//    var move = (transform.forward * input.y * walkSpeed + velocity) * Time.deltaTime;
//    _charCtrl.Move(move);
//}
#endregion

