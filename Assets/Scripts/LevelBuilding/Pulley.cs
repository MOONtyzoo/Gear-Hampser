using Interactables;
using TMPro;
using UnityEngine;

public class Pulley : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GearSlot gearSlot;
    [SerializeField] private TextMeshPro selectText;
    [SerializeField, TextArea(1, 5)] private string attachText;
    [SerializeField, TextArea(1, 5)] private string detachText;

    [Header("Animation")]
    [SerializeField] private SpriteRenderer outlineSprite;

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
        outlineSprite.enabled = true;
        selectText.gameObject.SetActive(true);
    }

    public void Deselect()
    {
        outlineSprite.enabled = false;
        selectText.gameObject.SetActive(false);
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
        selectText.text = gearSlot.HasGear() ? detachText : attachText;
    }
}
