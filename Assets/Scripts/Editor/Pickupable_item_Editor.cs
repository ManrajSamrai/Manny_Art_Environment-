// -----------------------------------------------------------------------------
// File: [Pickupable_Item_Editor]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [A custom editor to allow designers to hide/show any values pertaining the the base pickup object class.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [21/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace LostRealms.CustomEditors {
    [CustomEditor(typeof(Pickupable_Item_Base), true)]
    public class Pickupable_item_Editor :  Editor {
        private AnimBool _showValues;

#if UNITY_EDITOR
        protected virtual void OnEnable() {
            _showValues = new AnimBool(true);
            _showValues.valueChanged.AddListener(Repaint);
        }
#endif

        public override void OnInspectorGUI() {
            DrawBaseValues();
            base.OnInspectorGUI();
        }

        public void DrawBaseValues() {
            serializedObject.Update();
            SerializedProperty weight = serializedObject.FindProperty("<ItemWeight>k__BackingField");
            SerializedProperty throwable = serializedObject.FindProperty("<Throwable>k__BackingField");
            SerializedProperty locked = serializedObject.FindProperty("LockedInPlace");

            if (GUILayout.Button((_showValues.value ? "Hide" : "Show") + " Base Values")) _showValues.target = !_showValues.target;
            if (EditorGUILayout.BeginFadeGroup(_showValues.faded)) {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(weight);
                EditorGUILayout.PropertyField(throwable);
                EditorGUILayout.PropertyField(locked);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFadeGroup();
            serializedObject.ApplyModifiedProperties();
        }

    }
}