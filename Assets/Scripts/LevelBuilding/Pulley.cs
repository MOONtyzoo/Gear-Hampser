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

    [Header("Settings")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;

    [Header("Animation")]
    [SerializeField] private SpriteRenderer outlineSprite;

    public void Setup()
    {
        bool success = true;

        if (!startPoint)
        {
            Debug.LogError("Pulley start point is null!", this);
            success = false;
        }

        if (!endPoint)
        {
            Debug.LogError("Pulley end point is null!", this);
            success = false;
        }

        if (success)
        {
            Debug.Log("Pulley setup successful!", this);
            transform.position = startPoint.position;
        }
    }

    private void Awake()
    {
        Setup();
    }
    
    private void Update()
    {
        selectText.text = gearSlot.HasGear() ? detachText : attachText;
        transform.position = Vector3.Lerp(startPoint.position, endPoint.position, gearSlot.GetMechanismProgress());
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

    private void OnDrawGizmos()
    {
        if (startPoint) Gizmos.DrawWireSphere(startPoint.position, 0.2f);
        if (endPoint) Gizmos.DrawWireSphere(endPoint.position, 0.2f);
        if (startPoint && endPoint)
        {
            Gizmos.color = Color.burlywood;
            Gizmos.DrawLine(startPoint.position, endPoint.position);
        }
    }
}
