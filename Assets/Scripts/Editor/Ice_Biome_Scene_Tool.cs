// -----------------------------------------------------------------------------
// File: [Ice_Biome_Scene_Tool]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [A custom editor window that allows the designers to easier visualise various aspects of their levels, such as the overall bounds of the level and the radius of every heat source in the level.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [19/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.CustomEditors {
    public class Ice_Biome_Scene_Tool : EditorWindow { //Show bounds of level via gizmo component on an empty transform when button clicked. | Add a draw gizmo component to all heat sources and destroy when the button is clicked to hide them.

        //Controller bools
        private bool _showHeatSources = false;
        private bool _showLevelBounds = false;
        //
        private List<Gizmo_Drawer> _sceneHeatSources;
        private Transform _sceneLevelBounds;

        [MenuItem("Tools/Lost Realms/Ice Biome")]
        public static void ShowWindow() {
            EditorWindow.GetWindow(typeof(Ice_Biome_Scene_Tool));
        }

        private void OnEnable() {
            _sceneHeatSources = new List<Gizmo_Drawer>();
            
        }

        private void OnDisable() {
            if(_sceneLevelBounds != null) DestroyImmediate(_sceneLevelBounds.gameObject);
            foreach (Gizmo_Drawer drawer in _sceneHeatSources) {
                DestroyImmediate(drawer);
            }
        }

        private void OnGUI() {
            GUILayout.Label("Testing string", EditorStyles.boldLabel);
            //Gizmos.DrawWireCube(new Vector3(0, 5, 0), new Vector3(10, 10, 10));
            if (GUILayout.Button((_showHeatSources ? "Hide" : "Show") + " All Heat Source Radius")) {
                _showHeatSources = !_showHeatSources;
            }
            if (GUILayout.Button((_showLevelBounds ? "Hide" : "Show") + " Level Bounds")) {
                _showLevelBounds = !_showLevelBounds;
            }

            if (_showHeatSources) {

            }

            if (_showLevelBounds && _sceneLevelBounds == null) {
                GameObject obj = new GameObject();
                obj.transform.position = Vector3.zero;
                obj.name = "[=== SCENE DRAWER ===]";
                Gizmo_Drawer drawer = obj.AddComponent<Gizmo_Drawer>();
                drawer.SetSettings(new Gizmo_Drawer.GizmoSettings() { Size = Vector3.one * 10, Offset = new Vector3(0, 5, 0), GizmoType = Gizmo_Drawer.EditorGizmo.Cube });
                _sceneLevelBounds = obj.transform;
            } else if(_sceneLevelBounds != null && !_showLevelBounds) {
                DestroyImmediate(_sceneLevelBounds.gameObject);
            }
        }
    }
}