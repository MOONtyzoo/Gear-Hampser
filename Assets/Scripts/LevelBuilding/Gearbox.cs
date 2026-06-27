using System;
using Interactables;
using MoreMountains.Feedbacks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Gearbox : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GearSlot gearSlot;
    [SerializeField] private TextMeshPro selectedText;
    [SerializeField, TextArea(1, 5)] private string attachText;
    [SerializeField, TextArea(1, 5)] private string detachText;
    
    [Header("Animation")]
    [SerializeField] private SpriteRenderer outlineSpriteRenderer;
    [SerializeField] private SpriteRenderer bodySpriteRenderer;
    [SerializeField] private Sprite normalBodySprite;
    [SerializeField] private Sprite goldBodySprite;
    [SerializeField] private MMPositionShaker shaker;
    [SerializeField, Range(-50.0f, 50.0f)] private float motorTorque = 10.0f;
    
    [Header("Feedbacks")]
    [SerializeField] private MMF_Player engineOnFeedback;
    [SerializeField] private MMF_Player engineOffFeedback;

    private void Awake()
    {
        gearSlot.OnGearAttachedEvent += () => engineOnFeedback?.PlayFeedbacks();
        gearSlot.OnGearDetachedEvent += () => engineOffFeedback?.PlayFeedbacks();
    }

    public void Interact(Player player)
    {
        Gear gear = player.riddenGear;
        if (!gear) return;
        if (!gear.IsAttachedToSlot())
        {
            gear.AttachGear(gearSlot);
        }
        else
        {
            gear.DetachGear();
        }
    }

    public void Select()
    {
        outlineSpriteRenderer.enabled = true;
        selectedText.gameObject.SetActive(true);
    }

    public void Deselect()
    {
        outlineSpriteRenderer.enabled = false;
        selectedText.gameObject.SetActive(false);
    }

    public bool CanInteract(Player player)
    {
        if (gearSlot.HasGear())
        {
            if (player.GetState() == Player.StateKey.Gear && player.riddenGear == gearSlot.GetGear()) return true;
            return false;
        }

        return player.GetState() == Player.StateKey.Gear;
    }

    private void Update()
    {
        selectedText.text = gearSlot.HasGear() ? detachText : attachText;
        shaker.enabled = gearSlot.HasGear();
        bodySpriteRenderer.sprite = gearSlot.HasGear() ? goldBodySprite : normalBodySprite;
    }

    private void FixedUpdate()
    {
        if (gearSlot.HasGear()) gearSlot.GetGear().AddTorque(motorTorque);
    }
    
    public bool IsActivated() => gearSlot.HasGear();
}
