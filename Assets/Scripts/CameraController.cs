using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Camera camera;
    
    [SerializeField] private float roomTransitionDuration = 10.0f;

    private Coroutine roomTransitionRoutine;

    private void Awake()
    {
        camera = GetComponent<Camera>();
    }

    public void TransitionToPosition(Vector2 newPosition)
    {
        if (roomTransitionRoutine != null) StopCoroutine(roomTransitionRoutine);
        roomTransitionRoutine = StartCoroutine(TransitionToPositionRoutine(newPosition));
    }

    private IEnumerator TransitionToPositionRoutine(Vector2 newPosition)
    {
        float timer = 0.0f;
        float t = 0.0f;

        Vector2 oldPosition = transform.position;
        
        while (timer < roomTransitionDuration)
        {
            timer += Time.deltaTime;
            t = easeInOutSin(timer / roomTransitionDuration);
            Vector2 position2D = Vector2.Lerp(oldPosition, newPosition, t);
            transform.position = new Vector3(position2D.x, position2D.y, -10.0f);
            yield return new WaitForEndOfFrame();
        }
        
        roomTransitionRoutine = null;
    }

    private float easeInOutSin(float x) => -(Mathf.Cos(Mathf.PI * x) - 1.0f) / 2.0f;
    
    public void SetZoom(float zoom)  => camera.orthographicSize = zoom / 2;
}
