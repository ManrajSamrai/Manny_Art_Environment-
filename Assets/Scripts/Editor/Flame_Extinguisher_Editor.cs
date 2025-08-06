// -----------------------------------------------------------------------------
// File: [Flame_Extinguisher_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [Custom editor that allows the designers to toggle wind on/off in the zone by pressing a button and thus showing/hiding the values associated with the wind.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [19/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level.Hazards;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace LostRealms.CustomEditors {
    [CustomEditor(typeof(FlameExtinguisher))]
    public class Flame_Extinguisher_Editor : Editor {
        private AnimBool _showExtra;

#if UNITY_EDITOR
        private void OnEnable() {
            _showExtra = new AnimBool(false);
            _showExtra.valueChanged.AddListener(Repaint);
        }
#endif

        public override void OnInspectorGUI() {
            serializedObject.Update();
            //EditorGUILayout.PropertyField(serializedObject.FindProperty("_isWindZone"));
            //if (serializedObject.FindProperty("_isWindZone").boolValue) {
            //    serializedObject.FindProperty("_isWindZone").boolValue = false;
            //}
            bool isWind = serializedObject.FindProperty("_isWindZone").boolValue;
            if(GUILayout.Button((!isWind ? "Enable" : "Disable") + " Wind")) {
                isWind = !isWind;
            }
            _showExtra.target = isWind;

            if (EditorGUILayout.BeginFadeGroup(_showExtra.faded)) {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_windDirectionTransform"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_slowedMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_speedUpMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_detectionLayers"));
                
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFadeGroup();

            serializedObject.FindProperty("_isWindZone").boolValue = isWind;
            serializedObject.ApplyModifiedProperties();
        }
    }
}