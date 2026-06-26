using UnityEngine;
using UnityEditor;
using UnityEditor.UI;

// This makes our custom editor extend the built-in Button editor
// so we get all the default Button inspector functionality for free
[CustomEditor(typeof(LevelButton), true)]
[CanEditMultipleObjects]
public class LevelButtonEditor : AnimatedButtonEditor
{
    // SerializedProperties for our custom fields
    private SerializedProperty unlockedNormalSprite;
    private SerializedProperty unlockedHighlightSprite;
    private SerializedProperty lockedNormalSprite;
    private SerializedProperty lockedHighlightSprite;
    private SerializedProperty levelText;

    // Called when the editor is enabled
    protected override void OnEnable()
    {
        // Make sure to call the base class OnEnable to set up the default Button properties
        base.OnEnable();

        // Find our custom properties
        unlockedNormalSprite = serializedObject.FindProperty("unlockedNormalSprite");
        unlockedHighlightSprite = serializedObject.FindProperty("unlockedHighlightSprite");
        lockedNormalSprite = serializedObject.FindProperty("lockedNormalSprite");
        lockedHighlightSprite = serializedObject.FindProperty("lockedHighlightSprite");
        levelText = serializedObject.FindProperty("levelText");
    }

    // Override the OnInspectorGUI method to draw our custom properties
    public override void OnInspectorGUI()
    {
        // Update the serialized object
        serializedObject.Update();

        // Draw all the default Button inspector elements first
        base.OnInspectorGUI();

        // Add some space for clarity
        EditorGUILayout.Space();

        // Create our custom sections
        EditorGUILayout.LabelField("Level Button Properties", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(unlockedNormalSprite);
        EditorGUILayout.PropertyField(unlockedHighlightSprite);
        EditorGUILayout.PropertyField(lockedNormalSprite);
        EditorGUILayout.PropertyField(lockedHighlightSprite);
        EditorGUILayout.PropertyField(levelText);

        // Apply changes to the serialized object
        serializedObject.ApplyModifiedProperties();
    }
}
