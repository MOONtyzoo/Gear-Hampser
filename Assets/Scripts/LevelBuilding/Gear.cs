using System.Collections.Generic;
using Interactables;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gear : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private TextMeshPro text;
    [SerializeField] public Transform playerRideParent;
    [SerializeField] private Animator animator;
    [SerializeField] private Hitbox playerHitbox;
    [SerializeField] private Raycaster groundRaycaster;

    [Header("Settings")]
    [SerializeField] private bool autoAttachToSlot;
    [SerializeField] private GearSlot autoAttachSlot;

    [Header("Animation")]
    [SerializeField] private SpriteRenderer gearSprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    [SerializeField] private SpriteRenderer hampsterFrontSprite;
    [SerializeField] private SpriteRenderer hampsterBackSprite;
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private List<Sprite> gearSprites;
    [SerializeField] private List<Sprite> outlineSprites;
    [SerializeField, Range(1.0f, 3.0f)] private float rotationSpeedAdjustment = 1.0f;
    
    [Header("Feedbacks")]
    [SerializeField] private MMF_Player attachFeedback;
    [SerializeField] private MMF_Player detachFeedback;
    [SerializeField] private MMF_Player landFeedback;
    [SerializeField] private MMF_Player playerRideFeedback;
    [SerializeField] private MMF_Player playerRideEndFeedback;

    private Rigidbody2D rbody;
    private float groundSlope;
    
    private bool isAttachedToSlot;
    public bool isPlayerRiding;
    private GearSlot gearSlot;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        rbody.sharedMaterial = playerStats.gearPhysicsMat;
        
        Deselect();
        OnPlayerRideEnd(null);
        
        if (autoAttachToSlot) AttachGear(autoAttachSlot);
    }

    private void Update()
    {
        groundSlope = groundRaycaster.GetSlopeAngle();
        trail.enabled = isPlayerRiding;
        CalculateGearSprites();
    }

    private void FixedUpdate()
    {
        rbody.gravityScale = isAttachedToSlot ? 0.0f : playerStats.gearGravityScale;
        rbody.angularDamping = playerStats.gearDamping;
        if (isAttachedToSlot)
        {
            rbody.position = gearSlot.transform.position;
            rbody.linearVelocity = Vector2.zero;
        }
    }

    private void LateUpdate()
    {
        if (isAttachedToSlot)
        {
            transform.position = gearSlot.transform.position;
        }
    }

    public void Move(Vector2 moveInput)
    {
        float finalTorque = -moveInput.x * playerStats.gearTorque;
        if (groundSlope > playerStats.gearMaxSlopeAngle) finalTorque *= playerStats.gearMaxSlopeWeakening;
        rbody.AddTorque(finalTorque);
        rbody.position = rbody.position += moveInput * 0.1f * Time.fixedDeltaTime;
    }
    
    public void AddTorque(float torque) => rbody.AddTorque(torque);

    public void Interact(Player player)
    {
        player.RideGear(this);
    }

    public void Select()
    {
        text.gameObject.SetActive(true);
        outlineSprite.enabled = true;
    }

    public void Deselect()
    {
        text.gameObject.SetActive(false);
        outlineSprite.enabled = false;
    }
    
    public bool CanInteract(Player player) => player.GetState() == Player.StateKey.Hamster;

    public void AttachGear(GearSlot gearSlot, bool noFeedbacks = false)
    {
        isAttachedToSlot = true;
        this.gearSlot = gearSlot;
        gearSlot.OnGearAttached(this);
        if (!noFeedbacks) attachFeedback?.PlayFeedbacks();
    }

    public void DetachGear()
    {
        isAttachedToSlot = false;
        gearSlot.OnGearDetached();
        gearSlot = null;
        detachFeedback?.PlayFeedbacks();
    }
    
    public bool IsAttachedToSlot() => isAttachedToSlot;

    public void OnPlayerRideStart(Player player)
    {
        isPlayerRiding = true;
        playerHitbox.gameObject.SetActive(true);
        playerHitbox.OnHit += player.Die;
        hampsterFrontSprite.enabled = true;
        hampsterBackSprite.enabled = true;
        playerRideFeedback?.PlayFeedbacks();
    }

    public void OnPlayerRideEnd(Player player)
    {
        isPlayerRiding = false;
        playerHitbox.gameObject.SetActive(false);
        if (player) playerHitbox.OnHit -= player.Die;
        hampsterFrontSprite.enabled = false;
        hampsterBackSprite.enabled = false;
        playerRideEndFeedback?.PlayFeedbacks();
    }
    
    public void SetAnimationBlendX(float inputBlendX) => animator.SetFloat("InputBlendX", inputBlendX);

    private void CalculateGearSprites()
    {
        int numFrames = gearSprites.Count;

        float rotation = (rbody.rotation*rotationSpeedAdjustment + 180.0f / numFrames) % 360.0f;
        if (rotation < 0) rotation = 360.0f + rotation;

        int selectedFrame = Mathf.FloorToInt(rotation * numFrames / 360.0f);
        
        gearSprite.sprite = gearSprites[selectedFrame];
        outlineSprite.sprite = outlineSprites[selectedFrame];
    }
}
