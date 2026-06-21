using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Boxcaster groundBoxcaster;
    
    [Header("Hampster Mode")]
    [SerializeField, Range(1.0f, 20.0f)] private float walkSpeed;
    [SerializeField, Range(1.0f, 50.0f)] private float walkAccel;
    [SerializeField, Range(1.0f, 20.0f)] private float jumpForce;
    [SerializeField, Range(0.5f, 5.0f)] private float gravityScale;
    [SerializeField, Range(0.0f, 1.0f)] private float jumpBuffer;
    
    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
    private float timeSinceLastJumpInput;
    private float timeSinceLastJump;
    private InputAction interactAction;
    private InputAction restartAction;
    
    private Rigidbody2D rbody;
    
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        restartAction = InputSystem.actions.FindAction("Player/Restart");
        
        rbody = GetComponent<Rigidbody2D>();
    }
    
    private void Start()
    {
        
    }
    
    private void Update()
    {
        timeSinceLastJump += Time.deltaTime;
        timeSinceLastJumpInput += Time.deltaTime;
        if (jumpAction.triggered) timeSinceLastJumpInput = 0.0f;
        if (timeSinceLastJumpInput <= jumpBuffer && CanJump()) Jump();
        //print(timeSinceLastJump);
    }

    private void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        ApplyMovementForceX(moveInput.x * walkSpeed, walkAccel);
        rbody.gravityScale = gravityScale;
    }
    
    private void ApplyMovementForceX(float targetVelocityX, float forceMultiplier)
    {
        float forceX = (targetVelocityX - rbody.linearVelocityX) * forceMultiplier;
        rbody.AddForce(new Vector2(forceX, 0));
    }

    private void ApplyMovementForceY(float targetVelocityY, float forceMultipler)
    {
        float forceY = (targetVelocityY - rbody.linearVelocityY) * forceMultipler;
        rbody.AddForce(new Vector2(0, forceY));
    }

    private void Jump()
    {
        rbody.linearVelocity *= new Vector2(1.0f, 0.0f);
        rbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        timeSinceLastJump = 0.0f;
        timeSinceLastJumpInput = jumpBuffer + 0.1f;
        print("Jump!");
    }
    
    private bool CanJump() => IsGrounded() && timeSinceLastJump >= 0.15f;
    private bool IsGrounded() => groundBoxcaster.IsHitting();
}
