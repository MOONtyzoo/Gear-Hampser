using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Boxcaster groundBoxcaster;
    
    [Header("Hampster Mode")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float walkAccel;
    [SerializeField] private float jumpForce;
    
    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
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
        if (jumpAction.triggered && IsGrounded()) Jump();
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
        rbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    
    private bool IsGrounded() => groundBoxcaster.IsHitting();
}
