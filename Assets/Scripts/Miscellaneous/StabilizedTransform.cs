using UnityEngine;

/**
 * Act's as a child object of the parent, but it's rotation always remains unchanged
 */
public class StabilizedTransform : MonoBehaviour
{
    [SerializeField] private Vector2 offset;

    private void OnValidate()
    {
        transform.localPosition = offset;
    }

    private void LateUpdate()
    {
        transform.position = transform.parent.position + (Vector3)offset;
        transform.rotation = Quaternion.identity;
    }
}
