using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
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
    [SerializeField] private Transform levelButtonsParent;
    [SerializeField] private LevelButton levelButtonPrefab;
    [SerializeField] private TextMeshProUGUI levelTitleText1;
    [SerializeField] private TextMeshProUGUI levelTitleText2;
    [SerializeField] private List<LevelSO> levels;
    private LevelButton firstLevelButton;
    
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
        
        foreach (Transform child in levelButtonsParent)
        {
            Destroy(child.gameObject);
        }
        
        UnlockAllLevels();
        foreach (LevelSO level in levels)
        {
            LevelButton levelButton = Instantiate(levelButtonPrefab, levelButtonsParent);
            levelButton.SetLevelData(level);
            if (level.levelNumber == 1) firstLevelButton = levelButton;
        }
        
        HideAllScreens();
        SwitchScreen(Screens.Title);
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject)
        {
            if (EventSystem.current.currentSelectedGameObject.TryGetComponent(out LevelButton levelButton))
            {
                levelTitleText1.text = $"Level {levelButton.levelSO.levelNumber}";
                levelTitleText2.text = levelButton.levelSO.levelTitle;
            }
        }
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

    [ContextMenu("Reset Save")]
    private void ResetSave()
    {
        PlayerPrefs.DeleteAll();
    }

    [ContextMenu("Unlock All Levels")]
    private void UnlockAllLevels()
    {
        PlayerPrefs.SetInt("LevelsUnlocked", levels.Count);
        PlayerPrefs.Save();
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
        if (screen == Screens.LevelSelect) defaultSelection = firstLevelButton.gameObject;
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
