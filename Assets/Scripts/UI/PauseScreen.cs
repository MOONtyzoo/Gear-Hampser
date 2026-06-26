using System;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    public static event Action OnPause;
    public static event Action OnUnpause;
    
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    private MMTimeManager timeManager;
    
    private InputAction pauseAction;
    private InputAction cancelAction;

    private bool isPaused;
    private bool pauseDisabled;
    
    private void Awake()
    {
        timeManager = GetComponent<MMTimeManager>();
        
        pauseAction = InputSystem.actions.FindAction("Player/Pause");
        cancelAction = InputSystem.actions.FindAction("Player/Cancel");
        
        restartButton.onClick.AddListener(RestartButtonPressed);
        mainMenuButton.onClick.AddListener(MainMenuButton);
        quitButton.onClick.AddListener(QuitButtonPressed);
        
        HideScreen();
    }

    private void Update()
    {
        if (pauseDisabled) return;
        if (!isPaused && pauseAction.triggered) Pause();
        else if (isPaused && (pauseAction.triggered || cancelAction.triggered)) Unpause(); 
    }

    private void RestartButtonPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    private void MainMenuButton()
    {
        SceneManager.LoadScene(0);
    }

    private void QuitButtonPressed()
    {
        Application.Quit();
    }
    
    private void Pause()
    {
        timeManager.SetTimeScaleTo(0.0f);
        ShowScreen();
        isPaused = true;
        OnPause?.Invoke();
    }

    private void Unpause()
    {
        timeManager.SetTimeScaleTo(1.0f);
        HideScreen();
        isPaused = false;
        OnUnpause?.Invoke();
    }

    public bool IsPaused() => isPaused;

    public void DisablePausing()
    {
        pauseDisabled = true;
        Unpause();
    }
    
    private void ShowScreen()
    {
        canvasGroup.alpha = 1.0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
    }

    private void HideScreen()
    {
        canvasGroup.alpha = 0.0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        EventSystem.current.SetSelectedGameObject(null);
    }
}
