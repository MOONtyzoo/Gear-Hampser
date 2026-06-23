using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{
    public static Level Instance;
    
    [Header("Room Data")]
    [SerializeField] private Vector2 roomAspectRatio;
    [SerializeField, Range(1f, 50f)] private float roomWidthInTiles;
    [SerializeField] private float roomHeightInTiles;
    [SerializeField] private List<Vector2> roomPositions;
    
    private Player player;
    private Rigidbody2D playerRbody;
    private CameraController cameraController;
    private InputAction restartAction;
    
    private Vector2 currentRoomPosition;

    private void OnValidate()
    {
        roomWidthInTiles = Mathf.RoundToInt(roomWidthInTiles);
        roomHeightInTiles = roomWidthInTiles * roomAspectRatio.y / roomAspectRatio.x;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError($"{name} is a Singleton, there can not be more than one! Deleting duplicate...", this);
            Destroy(this);
        }
        
        restartAction = InputSystem.actions.FindAction("Player/Restart");
        
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();
        if (player == null) Debug.LogError("This level needs a player!", this);
        else playerRbody = player.GetComponent<Rigidbody2D>();
        
        cameraController = GameObject.FindGameObjectWithTag("MainCamera")?.GetComponent<CameraController>();
        if (cameraController == null) Debug.LogError("This level needs a cameraController!", this);
    }

    private void Start()
    {
        cameraController.SetZoom(roomHeightInTiles);
        cameraController.TransitionToPosition(RoomToWorldPosition(currentRoomPosition));
    }

    private void Update()
    {
        if (restartAction.triggered) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        UpdateRoomPosition();
    }

    public void UpdateRoomPosition(bool instant = false)
    {
        if (!player) return;
        Vector2 roomPosition = WorldToRoomPosition(playerRbody.position);
        if (roomPosition != currentRoomPosition)
        {
            currentRoomPosition = roomPosition;
            if (roomPositions.Contains(currentRoomPosition))
            {
                cameraController.TransitionToPosition(RoomToWorldPosition(currentRoomPosition), instant);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.lightSalmon;
        foreach (Vector2 roomPosition in roomPositions)
        {
            Vector3 center = RoomToWorldPosition(roomPosition);
            Vector3 size = new Vector3(roomWidthInTiles, roomHeightInTiles, 0.0f);
            Gizmos.DrawWireCube(center, size);
        }
    }
    
    private Vector2 WorldToRoomPosition(Vector2 position)
    {
        return new Vector2(Mathf.RoundToInt(position.x / roomWidthInTiles), Mathf.RoundToInt(position.y / roomHeightInTiles));
    }

    private Vector2 RoomToWorldPosition(Vector2 roomPosition)
    {
        return new Vector3(roomPosition.x * roomWidthInTiles, roomPosition.y * roomHeightInTiles, 0.0f);
    }
}
