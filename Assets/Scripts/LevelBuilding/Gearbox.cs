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
    }

    public void Deselect()
    {
        outlineSprite.enabled = false;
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
        
}
