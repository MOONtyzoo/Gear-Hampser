using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Pulley))]
public class PulleyEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Pulley myScript = (Pulley)target;
        if (GUILayout.Button("Setup Pulley"))
        {
            myScript.Setup();
        }
    }
}