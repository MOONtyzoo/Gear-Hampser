using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        nextLevelButton.onClick.AddListener(NextLevelButton);
        mainMenuButton.onClick.AddListener(MainMenuButton);
        
        HideScreen();
    }
    
    private void NextLevelButton()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        Debug.Log("Next scene index: " + nextSceneIndex + "");
        Debug.Log("Scene count: " + SceneManager.sceneCountInBuildSettings);
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    private void MainMenuButton()
    {
        SceneManager.LoadScene(0);
    }

    public void Win()
    {
        ShowScreen();
    }
    
    public void ShowScreen()
    {
        canvasGroup.alpha = 1.0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        EventSystem.current.SetSelectedGameObject(nextLevelButton.gameObject);
    }

    private void HideScreen()
    {
        canvasGroup.alpha = 0.0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        EventSystem.current.SetSelectedGameObject(null);
    }
}
