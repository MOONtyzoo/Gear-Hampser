using System;
using Interactables;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class Player : MonoBehaviour
{
    private StateMachine<StateKey, Player> stateMachine;
    private HamsterState hamsterState;
    public enum StateKey
    {
        Hamster,
        Gear
    }
    
    [Header("References")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private Boxcaster groundBoxcaster;
    [SerializeField] private Interactor interactor;
    [SerializeField] private GameObject visual;
    [SerializeField] private Animator animator;

    [Header("Debug")]
    [SerializeField] private TextMeshPro stateDebugText;
    [SerializeField] private bool showState;

    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
    private InputAction interactAction;
    private InputAction restartAction;
    
    private Rigidbody2D rbody;
    private Gear riddenGear;

    private float animInputBlendX;
    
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

        hamsterState = new HamsterState(this);
        stateMachine.AddState(StateKey.Hamster, hamsterState);
        
        var gearState = new GearState(this);
        stateMachine.AddState(StateKey.Gear, gearState);
        
        stateMachine.Begin(StateKey.Hamster);
    }

    private void Update()
    {
        if (interactAction.triggered) interactor.Interact();
        if (restartAction.triggered) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        stateDebugText.text = stateMachine.GetCurrentStateString();
        stateDebugText.gameObject.SetActive(showState);
        
        HandleAnimations();
        
        stateMachine.Update();
    }

    private void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        stateMachine.FixedUpdate();
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard")) Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard")) Die();
    }
    
    public void Die()
    {
        stateMachine.TransitionToState(StateKey.Hamster);
        Destroy(gameObject);
    }

    public void RideGear(Gear gear)
    {
        riddenGear = gear;
        stateMachine.TransitionToState(StateKey.Gear);
    }

    private void HandleAnimations()
    {
        float inputX = moveInput.x;
        float walkBlendTarget = moveInput.x == 0 ? 0 : moveInput.x / Mathf.Abs(moveInput.x);
        animInputBlendX = Mathf.Lerp(animInputBlendX, walkBlendTarget, Time.deltaTime * 8);
        
        animator.SetBool("IsMoving", moveInput.x != 0);
        animator.SetFloat("InputBlendX", animInputBlendX);
    }
}
