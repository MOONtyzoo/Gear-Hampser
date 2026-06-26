using UnityEngine;
using UnityEditor;
using UnityEditor.UI;

// This makes our custom editor extend the built-in Button editor
// so we get all the default Button inspector functionality for free
[CustomEditor(typeof(AnimatedButton), true)]
[CanEditMultipleObjects]
public class AnimatedButtonEditor : ButtonEditor
{
    // SerializedProperties for our custom fields
    private SerializedProperty normalSpriteProperty;
    private SerializedProperty highlightedSpriteProperty;
    private SerializedProperty hoverFeedbackProperty;
    private SerializedProperty clickFeedbackProperty;

    // Called when the editor is enabled
    protected override void OnEnable()
    {
        // Make sure to call the base class OnEnable to set up the default Button properties
        base.OnEnable();

        // Find our custom properties
        normalSpriteProperty = serializedObject.FindProperty("normalSprite");
        highlightedSpriteProperty = serializedObject.FindProperty("highlightedSprite");
        hoverFeedbackProperty = serializedObject.FindProperty("hoverFeedback");
        clickFeedbackProperty = serializedObject.FindProperty("clickFeedback");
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
        EditorGUILayout.LabelField("Animated Button Properties", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(normalSpriteProperty);
        EditorGUILayout.PropertyField(highlightedSpriteProperty);
        EditorGUILayout.PropertyField(hoverFeedbackProperty);
        EditorGUILayout.PropertyField(clickFeedbackProperty);

        // Apply changes to the serialized object
        serializedObject.ApplyModifiedProperties();
    }
}
