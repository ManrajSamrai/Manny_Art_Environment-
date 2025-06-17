// -----------------------------------------------------------------------------
// File: [Cold_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Zones that increase the cold counter when the player enters them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [16/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEditor;
using LostRealms.Level.Hazards;

[CustomEditor(typeof(Cold_Counter))]
public class ColdEditor : Editor
{
    private bool _constantFoldout = false;
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        _constantFoldout = EditorGUILayout.Foldout(_constantFoldout, "Constant Cold");
        if (_constantFoldout) {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_isConstant"));
            if (serializedObject.FindProperty("_isConstant").boolValue) {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantTickRate"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantIncrement"));
            }
        }
        EditorGUILayout.EndFoldoutHeaderGroup();
        EditorGUILayout.Space(50);
        EditorGUILayout.LabelField("[== Debug ==]");
        EditorGUILayout.LabelField($"Current Cold Count: {serializedObject.FindProperty("_currentCold").intValue}");
        serializedObject.ApplyModifiedProperties();
    }
}
