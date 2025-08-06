// -----------------------------------------------------------------------------
// File: [Moving_Platform_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [Custom editor to help clean up the inspector for designers & keep it looking tidy.]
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
    [CustomEditor(typeof(Moving_Platform))]
    public class Moving_Platform_Editor : Editor {

        private AnimBool _showExtra;

#if UNITY_EDITOR
        private void OnEnable() {
            _showExtra = new AnimBool(false);
            _showExtra.valueChanged.AddListener(Repaint);
        }
#endif
        public override void OnInspectorGUI() {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("_movePaths"));

            if (GUILayout.Button((_showExtra.target ? "Hide" : "Show") + " Movement Values")) {
                _showExtra.target = !_showExtra.target;
            }

            if (EditorGUILayout.BeginFadeGroup(_showExtra.faded)) {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_easingStyle"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_platformSpeed"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_stationaryTime"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_matchTargetRotation"));
                if (serializedObject.FindProperty("_matchTargetRotation").boolValue) EditorGUILayout.PropertyField(serializedObject.FindProperty("_platformRotationSpeed"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_performSquishChecks"));

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndFadeGroup();

            serializedObject.ApplyModifiedProperties();
        }
    }
}