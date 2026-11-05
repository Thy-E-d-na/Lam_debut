using UnityEngine;
using UnityEngine.InputSystem;


public enum PlayerState
{
    Normal,
    Fishing,
    FishingLocked,
    Talking,
    Paused
}
public class basicMovement : MonoBehaviour
{
    public PlayerState currentState { get; private set; } = PlayerState.Normal;

    private CharacterController charCtrl;
    private float gravity = -9.81f;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce;
    [SerializeField] private float rotateForce;
    private InputAction moveAction;
    [SerializeField] private InputActionReference jumpAction;
    Vector3 velocity;
    bool blockMove, blockRotate;

    private void Start()
    {
        charCtrl = GetComponent<CharacterController>();
        moveAction = InputSystem.actions["Move"];
        SetState(PlayerState.Normal);
       
    }

    public void SetState(PlayerState state)
    {
        currentState = state;
        blockMove = currentState == PlayerState.Fishing || currentState == PlayerState.Talking || currentState == PlayerState.FishingLocked;
        blockRotate = currentState == PlayerState.Talking || currentState == PlayerState.FishingLocked;
    }
    private void Update() 
    {
        Move();
        if(DialogueMngt.DiaInstance.isInDialogue)
        {
            SetState(PlayerState.Talking);
        }
       
    }

    void Move()
    {
        velocity.y += gravity * Time.deltaTime;
        var input = moveAction.ReadValue<Vector2>();
        if (input != Vector2.zero) Debug.Log("input=" + input + " state=" + currentState + " blockMove=" + blockMove + " timeScale=" + Time.timeScale);
        var dir = blockMove ? Vector3.zero : (transform.forward * input.y);
        var rot = blockRotate ? Vector3.zero : (transform.right * input.x).normalized;
        if (!blockMove && charCtrl.isGrounded && jumpAction.action.WasPressedThisFrame())
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
        if (rot != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rot), rotateForce * Time.deltaTime);
        }
        charCtrl.Move((dir * speed + velocity) * Time.deltaTime);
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


