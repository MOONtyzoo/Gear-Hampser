using Interactables;
using TMPro;
using UnityEngine;

public class Pulley : MonoBehaviour, IMechanism
{
    [Header("Settings")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    
    private Types type;
    private enum Types
    {
        Horizontal,
        Vertical
    }

    public bool ValidateMechanism()
    {
        if (!startPoint)
        {
            Debug.LogError("Pulley start point is null!", this);
            return false;
        }

        if (!endPoint)
        {
            Debug.LogError("Pulley end point is null!", this);
            return false;
        }
        
        if (startPoint == endPoint)
        {
            Debug.LogError("Pulley start and end points can not be the same!", this);
            return false;
        }
        
        if (Vector3.Distance(startPoint.position, endPoint.position) < 3.0f)
        {
            Debug.LogError("Pulley start and end points must be at least 3 tiles apart!", this);
            return false;
        } 
        
        bool isHorizontal = Mathf.Approximately(startPoint.position.y, endPoint.position.y);
        bool isVertical = Mathf.Approximately(startPoint.position.x, endPoint.position.x);
        if (isHorizontal && isVertical)
        {
            Debug.LogError("Pulley start and end points must be aligned horizontally or vertically!", this);
            return false;
        }
        type = isHorizontal ? Types.Horizontal : Types.Vertical;
        
        return true;
    }
    
    public void OnMechanismProgressUpdated(MechanismSystem system, float progress)
    {
        transform.position = GetPositionForProgress(progress);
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
        }
    }
}
