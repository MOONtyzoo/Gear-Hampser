using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Camera camera;
    
    [SerializeField] private float roomTransitionSpeed = 10.0f;

    private Vector2 targetPosition;

    private void Awake()
    {
        camera = GetComponent<Camera>();
    }

    private void Update()
    {
        Vector2 newPosition2D = Vector2.Lerp(transform.position, targetPosition, roomTransitionSpeed * Time.deltaTime);
        transform.position = new Vector3(newPosition2D.x, newPosition2D.y, -10.0f);
    }

    public void SetTargetPosition(Vector2 position)
    {
        targetPosition = position;
    }
    
    public void SetZoom(float zoom)
    {
        camera.orthographicSize = zoom / 2;
    }
}
