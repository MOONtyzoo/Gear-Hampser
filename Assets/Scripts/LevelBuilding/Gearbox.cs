using System;
using Interactables;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Gearbox : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GearSlot gearSlot;
    [SerializeField] private TextMeshPro selectedText;
    [SerializeField, TextArea(1, 5)] private string slotText;
    [SerializeField, TextArea(1, 5)] private string unslotText;
    
    [Header("Animation")]
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    [SerializeField, Range(-50.0f, 50.0f)] private float motorTorque = 10.0f;

    public void Interact(Player player)
    {
        Gear gear = player.riddenGear;
        if (!gear) return;
        if (!gear.IsSlotted())
        {
            gear.SlotGear(gearSlot);
        }
        else
        {
            gear.UnslotGear();
        }
    }

    public void Select()
    {
        outlineSprite.enabled = true;
        selectedText.gameObject.SetActive(true);
    }

    public void Deselect()
    {
        outlineSprite.enabled = false;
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
        selectedText.text = gearSlot.HasGear() ? unslotText : slotText;
    }

    private void FixedUpdate()
    {
        if (gearSlot.HasGear()) gearSlot.GetGear().AddTorque(motorTorque);
    }
}
