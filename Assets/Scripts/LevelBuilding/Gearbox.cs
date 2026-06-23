using Interactables;
using UnityEngine;

public class Gearbox : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform gearAttachPoint;
    
    [Header("Animation")]
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private SpriteRenderer outlineSprite;

    private bool hasGear = false;

    public void Interact(Player player)
    {
        Debug.Log("AAA");
    }

    public void Select()
    {
        outlineSprite.enabled = true;
    }

    public void Deselect()
    {
        outlineSprite.enabled = false;
    }
    
    public bool CanInteract() => !hasGear;
}
