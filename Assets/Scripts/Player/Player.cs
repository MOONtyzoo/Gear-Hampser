using StateMachine;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Player : MonoBehaviour
{
    private StateMachine<StateKey, Player> stateMachine;
    public enum StateKey
    {
        Hamster,
        Gear
    }
    
    [Header("References")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private Boxcaster groundBoxcaster;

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
        
        InitializeStateMachine();
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine<StateKey, Player>();

        var hamsterState = new HamsterState(this);
        stateMachine.AddState(StateKey.Hamster, hamsterState);
        
        var gearState = new GearState(this);
        stateMachine.AddState(StateKey.Gear, gearState);
        
        stateMachine.Begin(StateKey.Hamster);
    }

    private void Update()
    {
        stateMachine.Update();
    }

    private void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        stateMachine.FixedUpdate();
    }
}
