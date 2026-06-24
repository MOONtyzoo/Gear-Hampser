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
    [SerializeField, Range(0.0f, 1.0f)] private float startProgress;

    [Header("Animation")]
    [SerializeField] private SpriteRenderer outlineSprite;
    
    private Types type;
    private enum Types
    {
        Horizontal,
        Vertical
    }

    public void Setup()
    {
        if (!startPoint)
        {
            Debug.LogError("Pulley start point is null!", this);
            return;
        }

        if (!endPoint)
        {
            Debug.LogError("Pulley end point is null!", this);
            return;
        }
        
        if (startPoint == endPoint)
        {
            Debug.LogError("Pulley start and end points can not be the same!", this);
            return;
        }
        
        if (Vector3.Distance(startPoint.position, endPoint.position) < 3.0f)
        {
            Debug.LogError("Pulley start and end points must be at least 3 tiles apart!", this);
            return;
        } 
        
        bool isHorizontal = Mathf.Approximately(startPoint.position.y, endPoint.position.y);
        bool isVertical = Mathf.Approximately(startPoint.position.x, endPoint.position.x);
        if (isHorizontal && isVertical)
        {
            Debug.LogError("Pulley start and end points must be aligned horizontally or vertically!", this);
            return;
        }
        type = isHorizontal ? Types.Horizontal : Types.Vertical;
        
        Debug.Log("Pulley setup successful!", this);
        gearSlot.SetMechanismProgress(GetGridSnappedProgress(startProgress));
        transform.position = GetPositionForProgress(gearSlot.GetMechanismProgress());
    }

    private void Awake()
    {
        Setup();
    }
    
    private void Update()
    {
        selectText.text = gearSlot.HasGear() ? detachText : attachText;
        transform.position = GetPositionForProgress(gearSlot.GetMechanismProgress());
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

    private Vector2 GetPositionForProgress(float progress) => Vector2.Lerp(startPoint.position, endPoint.position, progress);
    private float GetProgressForPosition(Vector2 position)
    {
        if (type == Types.Horizontal) return Mathf.InverseLerp(startPoint.position.x, endPoint.position.x, position.x);
        if (type == Types.Vertical) return Mathf.InverseLerp(startPoint.position.y, endPoint.position.y, position.y);
        return 0.0f;
    }
    private float GetGridSnappedProgress(float progress)
    {
        Vector2 position = GetPositionForProgress(progress);
        Vector2 snappedPosition = GridSnapUtility.SnapVector(position, 0.5f);
        return GetProgressForPosition(snappedPosition);
    }

    private void OnDrawGizmos()
    {
        if (startPoint) Gizmos.DrawWireSphere(startPoint.position, 0.2f);
        if (endPoint) Gizmos.DrawWireSphere(endPoint.position, 0.2f);
        if (startPoint && endPoint)
        {
            Gizmos.color = Color.burlywood;
            Gizmos.DrawLine(startPoint.position, endPoint.position);

            Vector2 spawnPosition = GetPositionForProgress(GetGridSnappedProgress(startProgress));
            Gizmos.DrawCube(spawnPosition + Vector2.down * 0.1f, new Vector3(2.0f, 0.2f, 0.2f));
        }
    }
}
