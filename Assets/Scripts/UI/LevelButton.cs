using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class LevelButton : AnimatedButton
{
    [SerializeField] private Sprite unlockedNormalSprite;
    [SerializeField] private Sprite unlockedHighlightSprite;
    [SerializeField] private Sprite lockedNormalSprite;
    [SerializeField] private Sprite lockedHighlightSprite;
    
    [SerializeField] private TextMeshProUGUI levelText;
    
    public LevelSO levelSO;
    private bool isLocked;

    public void SetLevelData(LevelSO levelSO)
    {
        this.levelSO = levelSO;
        float levelsUnlocked = PlayerPrefs.GetInt("LevelsUnlocked", 1);
        isLocked = levelSO.levelNumber > levelsUnlocked;
        normalSprite = isLocked ? lockedNormalSprite : unlockedNormalSprite;
        highlightedSprite = isLocked ? lockedHighlightSprite : unlockedHighlightSprite;
        levelText.enabled = !isLocked;
        levelText.text = levelSO.levelNumber.ToString();
    }

    protected override void Awake()
    {
        base.Awake();
        onClick.AddListener(OnClick);
    }

    public void OnClick()
    {
        if (!isLocked)
        {
            string sceneName = levelSO.sceneName;
            SceneManager.LoadScene(sceneName);
        }
    }
    
    
}
