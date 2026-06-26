using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Title Screen")]
    [SerializeField] private CanvasGroup titleScreen;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    
    [Header("Level Select Screen")]
    [SerializeField] private CanvasGroup levelSelectScreen;
    [SerializeField] private Button levelBackButton;
    
    private Screens currentScreen;
    private enum Screens
    {
        Title,
        LevelSelect,
    }
    
    private Dictionary<Screens, CanvasGroup> screensDictionary = new();

    private void Awake()
    {
        screensDictionary.Add(Screens.Title, titleScreen);
        screensDictionary.Add(Screens.LevelSelect, levelSelectScreen);
        
        playButton.onClick.AddListener(PlayButton);
        quitButton.onClick.AddListener(QuitButton);
        levelBackButton.onClick.AddListener(LevelBackButton);
        
        HideAllScreens();
        SwitchScreen(Screens.Title);
    }

    private void PlayButton()
    {
        SwitchScreen(Screens.LevelSelect);
    }

    private void QuitButton()
    {
        Application.Quit();
    }

    private void LevelBackButton()
    {
        SwitchScreen(Screens.Title);
    }

    private void HideAllScreens()
    {
        foreach (KeyValuePair<Screens, CanvasGroup> screen in screensDictionary)
        {
            HideScreen(screen.Key);
        }
    }

    private void SwitchScreen(Screens newScreen)
    {
        HideScreen(currentScreen);
        ShowScreen(newScreen);
        currentScreen = newScreen;
    }

    private void ShowScreen(Screens screen)
    {
        CanvasGroup group = screensDictionary[screen];
        group.alpha = 1.0f;
        group.interactable = true;
        group.blocksRaycasts = true;

        GameObject defaultSelection = null;
        if (screen == Screens.Title) defaultSelection = playButton.gameObject;
        if (screen == Screens.LevelSelect) defaultSelection = levelBackButton.gameObject;
        EventSystem.current.SetSelectedGameObject(defaultSelection);
        
    }

    private void HideScreen(Screens screen)
    {
        CanvasGroup group = screensDictionary[screen];
        group.alpha = 0.0f;
        group.interactable = false;
        group.blocksRaycasts = false;
        EventSystem.current.SetSelectedGameObject(null);
    }
}
