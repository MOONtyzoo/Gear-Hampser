using System.Collections.Generic;
using Interactables;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gear : MonoBehaviour, IInteractable
{
    [SerializeField] private float torque;
    [SerializeField] private TextMeshPro text;
    [SerializeField] public Transform playerRideParent;

    [Header("Animation")]
    [SerializeField] private SpriteRenderer gearSprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    [SerializeField] private List<Sprite> gearSprites;
    [SerializeField] private List<Sprite> outlineSprites;

    private Rigidbody2D rbody;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        
        Deselect();
    }

    private void Update()
    {
        CalculateGearSprites();
    }

    public void Move(Vector2 moveInput)
    {
        float finalTorque = -moveInput.x * torque;
        rbody.AddTorque(finalTorque);
        rbody.AddForce(moveInput * 0.1f);
    }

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

    private void CalculateGearSprites()
    {
        int numFrames = gearSprites.Count;

        float rotation = (rbody.rotation + 180.0f / numFrames) % 360.0f;
        if (rotation < 0) rotation = 360.0f + rotation;

        int selectedFrame = Mathf.FloorToInt(rotation * numFrames / 360.0f);
        
        gearSprite.sprite = gearSprites[selectedFrame];
        outlineSprite.sprite = outlineSprites[selectedFrame];
    }
}
