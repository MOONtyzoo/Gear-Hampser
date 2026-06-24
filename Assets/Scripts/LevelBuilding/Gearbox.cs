using Interactables;
using UnityEngine;

public class Gearbox : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GearSlot gearSlot;
    
    [Header("Animation")]
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private SpriteRenderer outlineSprite;

    public void Interact(Player player)
    {
        Gear gear = player.riddenGear;
        gear?.SlotGear(gearSlot);
    }

    public void Select()
    {
        outlineSprite.enabled = true;
    }

    public void Deselect()
    {
        outlineSprite.enabled = false;
    }
    
    public bool CanInteract(Player player) => player.GetState() == Player.StateKey.Gear;
}
