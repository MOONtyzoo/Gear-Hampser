using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gearboxTrackerText;
    [SerializeField] private WinScreen winScreen;
    [SerializeField] private PauseScreen pauseScreen;
    [SerializeField] private CanvasGroup deathScreen;

    [SerializeField] private MMF_Player winScreenFeedback;

    public void SetGearboxesActivated(int gearboxesActivated, int gearboxesTotal)
    {
        gearboxTrackerText.text = $"{gearboxesActivated.ToString()}/{gearboxesTotal.ToString()}";
    }

    public void ShowWinScreen()
    {
        winScreen.ShowScreen();
        winScreenFeedback?.PlayFeedbacks();
        int levelsUnlocked = Mathf.Max(PlayerPrefs.GetInt("LevelsUnlocked", 1), SceneManager.GetActiveScene().buildIndex + 1);
        PlayerPrefs.SetInt("LevelsUnlocked", levelsUnlocked);
    }

    public void DisablePauseScreen()
    {
        pauseScreen.DisablePausing();
    }

    public void ShowDeathScreen()
    {
        deathScreen.alpha = 1.0f;
        deathScreen.interactable = true;
        deathScreen.blocksRaycasts = true;
    }
}
