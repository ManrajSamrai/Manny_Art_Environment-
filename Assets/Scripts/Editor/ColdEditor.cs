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
using UnityEditor.AnimatedValues;
using UnityEngine;

[CustomEditor(typeof(Cold_Counter))]
public class ColdEditor : Editor
{
    private AnimBool _showPlayer;
    private AnimBool _showVFX;
    private AnimBool _showConstant;

#if UNITY_EDITOR
    private void OnEnable() {
        _showPlayer = new AnimBool(false);
        _showVFX = new AnimBool(false);
        _showConstant = new AnimBool(false);
        _showPlayer.valueChanged.AddListener(Repaint);
        _showVFX.valueChanged.AddListener(Repaint);
        _showConstant.valueChanged.AddListener(Repaint);
    }
#endif
    public override void OnInspectorGUI() {
        serializedObject.Update();

        bool isConstant = serializedObject.FindProperty("_isConstant").boolValue;

        if (GUILayout.Button((!_showVFX.target ? "Show" : "Hide") + " VFX Fields")) _showVFX.target = !_showVFX.target;

        if (EditorGUILayout.BeginFadeGroup(_showVFX.faded)) {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_vignetteFadeInSpeed"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_iceFullscreenMaterial"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_fullscreenFreezeFeature"));
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFadeGroup();
        if(GUILayout.Button((!_showPlayer.target ? "Show" : "Hide") + " Player Fields")) _showPlayer.target = !_showPlayer.target;


        if (EditorGUILayout.BeginFadeGroup(_showPlayer.faded)) {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_player"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_respawnLocation"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_playerIceBlock"));
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFadeGroup();
        if (GUILayout.Button((!isConstant ? "Enable" : "Disable") + " Constant Cold Buildup")) isConstant = !isConstant;

        _showConstant.target = isConstant;

        if (EditorGUILayout.BeginFadeGroup(_showConstant.faded)) {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantTickRate"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantIncrement"));
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFadeGroup();
        serializedObject.FindProperty("_isConstant").boolValue = isConstant;
        serializedObject.ApplyModifiedProperties();
    }

    #region oldCode
    //public override void OnInspectorGUI() {
    //    base.OnInspectorGUI();
    //    _constantFoldout = EditorGUILayout.Foldout(_constantFoldout, "Constant Cold");
    //    if (_constantFoldout) {
    //        EditorGUILayout.PropertyField(serializedObject.FindProperty("_isConstant"));
    //        if (serializedObject.FindProperty("_isConstant").boolValue) {
    //            EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantTickRate"));
    //            EditorGUILayout.PropertyField(serializedObject.FindProperty("_constantIncrement"));
    //        }
    //    }
    //    EditorGUILayout.EndFoldoutHeaderGroup();
    //    EditorGUILayout.Space(50);
    //    EditorGUILayout.LabelField("[== Debug ==]");
    //    EditorGUILayout.LabelField($"Current Cold Count: {serializedObject.FindProperty("_currentCold").intValue}");
    //    serializedObject.ApplyModifiedProperties();
    //}
    #endregion
}
