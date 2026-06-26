using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    
    [Header("Room Data")]
    [SerializeField] private Vector2 roomAspectRatio;
    [SerializeField, Range(1f, 50f)] private float roomWidthInTiles;
    [SerializeField] private float roomHeightInTiles;
    [SerializeField] private List<Vector2> roomPositions;
    
    private Player player;
    private Rigidbody2D playerRbody;
    private CameraController cameraController;
    private Gearbox[] gearboxes;
    
    private InputAction restartAction;
    
    private GameUI gameUI;
    private bool isGameOver;
    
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
        
        PauseScreen.OnPause += OnPause;
        PauseScreen.OnUnpause += OnUnpause;
        
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();
        if (player) player.OnDeath += OnPlayerDied;
        cameraController = GameObject.FindGameObjectWithTag("MainCamera")?.GetComponent<CameraController>();
        gearboxes = GameObject.FindGameObjectsWithTag("Gearbox").Select(x => x.GetComponent<Gearbox>()).ToArray();
        gameUI = FindFirstObjectByType<GameUI>();
        ValidateLevel();
    }

    public void ValidateLevel()
    {
        bool isValid = true;
        
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();
        if (!player)
        {
            Debug.LogError("This level needs a player!", this);
            isValid = false;
        }
        else playerRbody = player.GetComponent<Rigidbody2D>();
        
        cameraController = GameObject.FindGameObjectWithTag("CameraRig")?.GetComponent<CameraController>();
        if (!cameraController)
        {
            Debug.LogError("This level needs a cameraController!", this);
            isValid = false;
        }
        
        gearboxes = GameObject.FindGameObjectsWithTag("Gearbox").Select(x => x.GetComponent<Gearbox>()).ToArray();
        if (gearboxes.Length == 0)
        {
            Debug.LogError("This level has no gearboxes!", this);
            isValid = false;
        }
        
        Gear[] gears = GameObject.FindGameObjectsWithTag("Gear").Select(x => x.GetComponent<Gear>()).ToArray();
        if (gears.Length < gearboxes.Length)
        {
            Debug.LogError($"This level has less gears ({gears.Length}) than gearboxes ({gearboxes.Length})", this);
            isValid = false;
        }
        
        if (isValid) Debug.Log("Level validated! It's all good!");
    }
    
    private void Start()
    {
        player.EnableInputs();
        restartAction.Enable();
        cameraController.SetZoom(roomHeightInTiles);
        cameraController.TransitionToPosition(RoomToWorldPosition(currentRoomPosition));
        MMTimeManager.Instance.SetTimeScaleTo(1.0f);
    }

    private void Update()
    {
        if (isGameOver) return;
        
        if (restartAction.triggered) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        gameUI.SetGearboxesActivated(GetActivatedGearboxes(), gearboxes.Length);
        if (GetActivatedGearboxes() >= gearboxes.Length)
        {
            WinGame();
        }
        
        UpdateRoomPosition();
    }

    private void WinGame()
    {
        isGameOver = true;
        gameUI.DisablePauseScreen();
        gameUI.ShowWinScreen();
        player.DisableInputs();
    }

    private void OnPause()
    {
        player.DisableInputs();
        restartAction.Disable();
    }

    private void OnUnpause()
    {
        player.EnableInputs();
        restartAction.Enable();
    }

    private void OnPlayerDied()
    {
        restartAction.Disable();
        player.DisableInputs();
        gameUI.ShowDeathScreen();
        gameUI.DisablePauseScreen();
        StartCoroutine(DeathScreenCoroutine());
    }

    private IEnumerator DeathScreenCoroutine()
    {
        yield return new WaitForSeconds(1.0f);

        bool anyButtonPressed = false;
        while (!anyButtonPressed)
        {
            if (Keyboard.current != null)
            {
                foreach (var key in Keyboard.current.allKeys)
                {
                    if (key.wasPressedThisFrame)
                    {
                        anyButtonPressed = true;
                    }
                }
            }
            
            if (Gamepad.current != null)
            {
                foreach (var control in Gamepad.current.allControls)
                {
                    if (control is ButtonControl button && button.wasPressedThisFrame)
                    {
                        anyButtonPressed = true;
                    }
                }
            }

            yield return null;
        }
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   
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
        Gizmos.color = Color.darkOrange;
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
    
    private int GetActivatedGearboxes() => gearboxes.Count(x => x.IsActivated());
}
