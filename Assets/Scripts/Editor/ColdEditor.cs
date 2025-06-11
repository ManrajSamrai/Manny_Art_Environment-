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
// Date last modified: [06/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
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
