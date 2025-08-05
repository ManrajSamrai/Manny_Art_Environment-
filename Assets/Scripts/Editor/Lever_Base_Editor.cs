// -----------------------------------------------------------------------------
// File: [Lever_Base_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [26/06/2025]
// Description: [A custom editor to allow designers to hide/show any values pertaining the the base lever object class.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [26/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace LostRealms.CustomEditors {
    [CustomEditor(typeof(Lever_Base), true)]
    public class Lever_Base_Editor : Editor {
        private AnimBool _showValues;

#if UNITY_EDITOR
        protected virtual void OnEnable() {
            _showValues = new AnimBool(false);
            _showValues.valueChanged.AddListener(Repaint);
        }
#endif

        public override void OnInspectorGUI() {
            DrawBaseValues();
            base.OnInspectorGUI();
        }

        public void DrawBaseValues() {
            serializedObject.Update();
            
            if (GUILayout.Button((_showValues.value ? "Hide" : "Show") + " Base Values")) _showValues.target = !_showValues.target;
            if (EditorGUILayout.BeginFadeGroup(_showValues.faded)) {
                EditorGUI.indentLevel++;
                //EditorGUILayout.PropertyField(serializedObject.FindProperty("_activationTargets"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_activationType"));
                Lever_Type leverType = (Lever_Type)serializedObject.FindProperty("_activationType").intValue;
                switch (leverType) {
                    case Lever_Type.Timed:
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("_timedDelay"));
                        break;
                    case Lever_Type.Continuous:
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("_continuousTickRate"));
                        break;
                }
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFadeGroup();
            serializedObject.ApplyModifiedProperties();
        }
    }
}