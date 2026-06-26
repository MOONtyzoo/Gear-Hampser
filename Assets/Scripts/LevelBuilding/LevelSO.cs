using UnityEngine;

[CreateAssetMenu(fileName = "LevelSO", menuName = "Scriptable Objects/LevelSO")]
public class LevelSO : ScriptableObject
{
    [SerializeField] public int levelNumber;
    [SerializeField, TextArea(1, 5)] public string levelTitle;
    [SerializeField] public string sceneName;
}
