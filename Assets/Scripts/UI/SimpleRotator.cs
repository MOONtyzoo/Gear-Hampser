using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    [SerializeField, Range(-180.0f, 180.0f)] private float rotationSpeed;

    private void Update()
    {
        transform.Rotate(Vector3.forward, rotationSpeed * Time.unscaledDeltaTime);
    }
}
