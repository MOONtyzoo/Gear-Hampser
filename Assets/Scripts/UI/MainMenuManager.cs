using System.Collections.Generic;
using UnityEngine;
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
            HideCanvasGroup(screen.Value);
        }
    }

    private void SwitchScreen(Screens newScreen)
    {
        CanvasGroup oldScreenGroup = screensDictionary[currentScreen];
        CanvasGroup newScreenGroup = screensDictionary[newScreen];
        
        HideCanvasGroup(oldScreenGroup);
        ShowCanvasGroup(newScreenGroup);
        
        currentScreen = newScreen;
    }

    private void ShowCanvasGroup(CanvasGroup group)
    {
        group.alpha = 1.0f;
        group.interactable = true;
        group.blocksRaycasts = true;
    }

    private void HideCanvasGroup(CanvasGroup group)
    {
        group.alpha = 0.0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }
}
