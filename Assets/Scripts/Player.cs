using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Boxcaster groundBoxcaster;
    
    [Header("Hampster Mode")]
    [SerializeField, Range(1.0f, 20.0f)] private float walkSpeed;
    [SerializeField, Range(1.0f, 50.0f)] private float walkAccel;
    [SerializeField, Range(0.1f, 3.0f)] private float jumpDuration;
    [SerializeField, Range(0.1f, 10.0f)] private float jumpHeight;
    [Tooltip("What portion of velocity is cut off when releasing jump in mid-air")]
    [SerializeField, Range(0.0f, 1.0f)] private float jumpCutoff;
    [Tooltip("Multiplies gravity when falling")]
    [SerializeField, Range(1.0f, 10.0f)] private float downGravMult;
    [Tooltip("How much time the jump input is buffered for. Useful for pressing a jump input just before landing on ground.")]
    
    [Header("Assists")]
    [SerializeField, Range(0.0f, 1.0f)] private float jumpBuffer;
    [SerializeField, Range(0.0f, 1.0f)] private float coyoteTime;
    
    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
    private float timeSinceLastJumpInput;
    private float timeSinceLastJump;
    private float timeSinceLastGrounded;
    private InputAction interactAction;
    private InputAction restartAction;

    private float jumpVelocity;
    private float gravity;
    private float gravityMult;
    
    private Rigidbody2D rbody;
    
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        restartAction = InputSystem.actions.FindAction("Player/Restart");
        
        rbody = GetComponent<Rigidbody2D>();
        CalibrateJumpSettings();
    }

    private void OnValidate()
    {
        if (!rbody) rbody = GetComponent<Rigidbody2D>();
        CalibrateJumpSettings();
    }
    
    private void Start()
    {
        
    }
    
    private void Update()
    {
        HandleJumping();
    }

    private void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        ApplyMovementForceX(moveInput.x * walkSpeed, walkAccel);

        gravityMult = rbody.linearVelocityY < 0 ? downGravMult : 1.0f;
        rbody.gravityScale = gravity * gravityMult;
        Debug.Log(rbody.gravityScale);
    }
    
    private void HandleJumping()
    {
        timeSinceLastGrounded += Time.deltaTime;
        if (IsGrounded()) timeSinceLastGrounded = 0.0f;
        
        timeSinceLastJump += Time.deltaTime;
        timeSinceLastJumpInput += Time.deltaTime;
        if (jumpAction.triggered) timeSinceLastJumpInput = 0.0f;
        
        if (timeSinceLastJumpInput <= jumpBuffer && CanJump()) Jump();
        if (jumpAction.WasReleasedThisFrame() && rbody.linearVelocityY > 0) rbody.linearVelocityY = Mathf.Lerp(rbody.linearVelocityY, 0, jumpCutoff);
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
        rbody.linearVelocityY = jumpVelocity;
        timeSinceLastJump = 0.0f;
        
        // Ensures that jump buffering and coyote time are disabled after a jump
        timeSinceLastJumpInput = jumpBuffer + 0.1f;
        timeSinceLastGrounded = coyoteTime + 0.1f;
    }

    // Jump Settings based on https://www.desmos.com/calculator/eru1tmlz7m
    private void CalibrateJumpSettings()
    {
        jumpVelocity = 4 * jumpHeight / jumpDuration;
        gravity = -8 * jumpHeight / Mathf.Pow(jumpDuration, 2) / Physics2D.gravity.y;
    }
        
    private bool CanJump() => timeSinceLastGrounded <= coyoteTime && timeSinceLastJump >= 0.15f;
    private bool IsGrounded() => groundBoxcaster.IsHitting();
}
