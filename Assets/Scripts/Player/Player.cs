using System;
using System.Collections;
using Interactables;
using MoreMountains.Feedbacks;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class Player : MonoBehaviour
{
    public event Action OnDeath;
    
    private StateMachine<StateKey, Player> stateMachine;
    private HamsterState hamsterState;
    public enum StateKey
    {
        Hamster,
        Gear
    }
    
    [Header("References")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private Raycaster groundRaycaster;
    [SerializeField] private Boxcaster groundBoxcaster;
    [SerializeField] private Interactor interactor;
    [SerializeField] private GameObject visual;
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem poofParticlesPrefab;
    [SerializeField] private TrailRenderer trail;
    
    [Header("Feedbacks")]
    [SerializeField] private MMF_Player jumpFeedback;
    [SerializeField] private MMF_Player landFeedback;
    [SerializeField] private MMF_Player deathFeedback;

    [Header("Debug")]
    [SerializeField] private TextMeshPro stateDebugText;
    [SerializeField] private bool showState;

    private InputAction moveAction;
    private Vector2 moveInput;
    private InputAction jumpAction;
    private InputAction interactAction;
    
    private Rigidbody2D rbody;
    public Gear riddenGear;

    private float animInputBlendX;
    
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        interactAction = InputSystem.actions.FindAction("Player/Interact");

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

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard")) Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("WarpPipe"))
        {
            WarpPipe pipe = other.GetComponent<WarpPipe>();
            if (!pipe.IsOnCooldown()) pipe.WarpPlayer(this);
        }
    }
    
    public void Die()
    {
        Instantiate(poofParticlesPrefab, transform.position, Quaternion.Euler(-90.0f, 0.0f, 0.0f));
        stateMachine.TransitionToState(StateKey.Hamster);
        Destroy(gameObject);
        OnDeath?.Invoke();
        deathFeedback?.PlayFeedbacks();
    }

    public void RideGear(Gear gear)
    {
        riddenGear = gear;
        stateMachine.TransitionToState(StateKey.Gear);
    }

    public void ClearTrail()
    {
        trail.Clear();
        trail.enabled = false;
        StartCoroutine(ClearTrailCoroutine());
    }

    public void EnableInputs()
    {
        moveAction.Enable();
        jumpAction.Enable();
        interactAction.Enable();
        moveInput = Vector2.zero;
    }

    public void DisableInputs()
    {
        moveAction.Disable();
        jumpAction.Disable();
        interactAction.Disable();
        moveInput = Vector2.zero;
    }
        
    private IEnumerator ClearTrailCoroutine()
    {
        trail.Clear();
        for (int i = 0; i < 12; i++)
        {
            yield return new WaitForEndOfFrame();
            trail.Clear();
        }
        trail.enabled = true;
    }

    private void HandleAnimations()
    {
        float inputX = moveInput.x;
        float walkBlendTarget = moveInput.x == 0 ? 0 : moveInput.x / Mathf.Abs(moveInput.x);
        animInputBlendX = Mathf.Lerp(animInputBlendX, walkBlendTarget, Time.deltaTime * 8);
        
        animator.SetBool("IsMoving", moveInput.x != 0);
        animator.SetFloat("InputBlendX", animInputBlendX);
    }
    
    public StateKey GetState() => stateMachine.GetCurrentState();
}
