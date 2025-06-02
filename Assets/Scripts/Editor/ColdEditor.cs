using UnityEngine;
using UnityEditor;
using LostRealms.Level.Hazards;

[CustomEditor(typeof(Cold_Counter))]
public class ColdEditor : Editor
{

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        EditorGUILayout.Space(50);
        EditorGUILayout.LabelField("[== Debug ==]");
        EditorGUILayout.LabelField($"Current Cold Count: {serializedObject.FindProperty("_currentCold").intValue}");
    }
}
