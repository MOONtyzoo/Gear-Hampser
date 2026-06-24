using System.Collections.Generic;
using Interactables;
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

    [Header("Animation")]
    [SerializeField] private SpriteRenderer gearSprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    [SerializeField] private SpriteRenderer hampsterFrontSprite;
    [SerializeField] private SpriteRenderer hampsterBackSprite;
    [SerializeField] private List<Sprite> gearSprites;
    [SerializeField] private List<Sprite> outlineSprites;
    [SerializeField, Range(1.0f, 3.0f)] private float rotationSpeedAdjustment = 1.0f;

    private Rigidbody2D rbody;
    private float groundSlope;
    
    private bool isAttachedToSlot;
    private GearSlot gearSlot;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        rbody.sharedMaterial = playerStats.gearPhysicsMat;
        
        DisablePlayerHitbox(null);
        Deselect();
    }

    private void Update()
    {
        rbody.gravityScale = isAttachedToSlot ? 0.0f : playerStats.gearGravityScale;
        if (isAttachedToSlot)
        {
            rbody.position = gearSlot.transform.position;
            rbody.linearVelocity = Vector2.zero;
        }
        
        rbody.angularDamping = playerStats.gearDamping;
        groundSlope = groundRaycaster.GetSlopeAngle();
        CalculateGearSprites();
    }

    public void Move(Vector2 moveInput)
    {
        float finalTorque = -moveInput.x * playerStats.gearTorque;
        if (groundSlope > playerStats.gearMaxSlopeAngle) finalTorque *= playerStats.gearMaxSlopeWeakening;
        rbody.AddTorque(finalTorque);
        rbody.AddForce(moveInput * 0.1f);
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

    public void AttachGear(GearSlot gearSlot)
    {
        isAttachedToSlot = true;
        this.gearSlot = gearSlot;
        gearSlot.OnGearAttached(this);
    }

    public void DetachGear()
    {
        isAttachedToSlot = false;
        gearSlot.OnGearDetached(this);
        gearSlot = null;
    }
    
    public bool IsAttachedToSlot() => isAttachedToSlot;

    public void EnablePlayerHitbox(Player player)
    {
        playerHitbox.gameObject.SetActive(true);
        playerHitbox.OnHit += player.Die;
    }

    public void DisablePlayerHitbox(Player player)
    {
        playerHitbox.gameObject.SetActive(false);
        if (player != null) playerHitbox.OnHit -= player.Die;
    }

    public void ShowGearHampsterSprite()
    {
        hampsterFrontSprite.enabled = true;
        hampsterBackSprite.enabled = true;
    }

    public void HideGearHampsterSprite()
    {
        hampsterFrontSprite.enabled = false;
        hampsterBackSprite.enabled = false;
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
