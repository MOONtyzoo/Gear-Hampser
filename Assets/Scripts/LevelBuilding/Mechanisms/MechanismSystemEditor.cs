using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MechanismSystem))]
public class MechanismSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        MechanismSystem myScript = (MechanismSystem)target;
        if (GUILayout.Button("Setup System"))
        {
            myScript.Setup();
        }
    }
}