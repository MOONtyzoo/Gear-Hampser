using UnityEngine;
using UnityEngine.InputSystem;

/*
 * TODO:
 * 1. Faster downwards gravity
 * 2. Variable jump height
 * 3. Coyote Time
 */
public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Boxcaster groundBoxcaster;
    
    [Header("Hampster Mode")]
    [SerializeField, Range(1.0f, 20.0f)] private float walkSpeed;
    [SerializeField, Range(1.0f, 50.0f)] private float walkAccel;
    [SerializeField, Range(0.1f, 3.0f)] private float jumpDuration;
    [SerializeField, Range(0.1f, 10.0f)] private float jumpHeight;
    [SerializeField, Range(0.0f, 1.0f)] private float jumpBuffer;
    
    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
    private float timeSinceLastJumpInput;
    private float timeSinceLastJump;
    private InputAction interactAction;
    private InputAction restartAction;

    private float jumpVelocity;
    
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
        timeSinceLastJump += Time.deltaTime;
        timeSinceLastJumpInput += Time.deltaTime;
        if (jumpAction.triggered) timeSinceLastJumpInput = 0.0f;
        if (timeSinceLastJumpInput <= jumpBuffer && CanJump()) Jump();
    }

    private void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        ApplyMovementForceX(moveInput.x * walkSpeed, walkAccel);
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
        timeSinceLastJumpInput = jumpBuffer + 0.1f;
    }

    // Jump Settings based on https://www.desmos.com/calculator/eru1tmlz7m
    private void CalibrateJumpSettings()
    {
        jumpVelocity = 4 * jumpHeight / jumpDuration;
        float newGravity = -8 * jumpHeight / Mathf.Pow(jumpDuration, 2);
        SetGravity(newGravity);
    }

    private void SetGravity(float newGravity)
    {
        rbody.gravityScale = newGravity / Physics2D.gravity.y;
    }
        
    private bool CanJump() => IsGrounded() && timeSinceLastJump >= 0.15f;
    private bool IsGrounded() => groundBoxcaster.IsHitting();
}
