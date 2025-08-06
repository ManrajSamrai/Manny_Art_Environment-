// -----------------------------------------------------------------------------
// File: [Power_Core_Station_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [Custom editor to help keep the inspector clean and tidy for the designers.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [19/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace LostRealms.CustomEditors {
    [CustomEditor(typeof(Power_Core_Station))]
    public class Power_Core_Station_Editor : Editor {

        private AnimBool _showSockets;

#if UNITY_EDITOR
        private void OnEnable() {
            _showSockets = new AnimBool(false);
            _showSockets.valueChanged.AddListener(Repaint);
        }
#endif

        public override void OnInspectorGUI() {
            serializedObject.Update();
            if (GUILayout.Button((_showSockets.target ? "Hide" : "Show") + " Socket Values")) {
                _showSockets.target = !_showSockets.target;
            }

            if (EditorGUILayout.BeginFadeGroup(_showSockets.faded)) {
                EditorGUI.indentLevel++;

                EditorGUILayout.PropertyField(serializedObject.FindProperty("_socketType"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_requiredCoreColour"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_socketPosition"));

                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFadeGroup();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_switchTargets"));

            serializedObject.ApplyModifiedProperties();
        }
    }
}