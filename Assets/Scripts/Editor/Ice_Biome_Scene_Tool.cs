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
// Date last modified: [21/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using LostRealms.Level;
using LostRealms.Util;

namespace LostRealms.CustomEditors {
    public class Ice_Biome_Scene_Tool : EditorWindow { //Show bounds of level via gizmo component on an empty transform when button clicked. | Add a draw gizmo component to all heat sources and destroy when the button is clicked to hide them.

        //Controller bools
        private bool _showHeatSources = false;
        private bool _showLevelBounds = false;
        private bool _showGroundSetup = false;
        //
        private Dictionary<Heat_Source, Gizmo_Drawer> _sceneHeatSources;
        private Gizmo_Drawer _sceneLevelBounds;
        private Vector3 _levelBounds = new Vector3(14, 12, 14);
        private Vector3 _levelOffset = new Vector3(0, 6, 0);
        private Color _heatSourceColour = new Color(1f, 0.6470588f, 0f, 1f);

        //Ground Setup Values
        private Transform _groundPoint01;
        private Transform _groundPoint02;
        private Editor_Material_Holder _materialHolder;

        [MenuItem("Tools/Lost Realms/Ice Biome")]
        public static void ShowWindow() {
            Ice_Biome_Scene_Tool tool = EditorWindow.GetWindow<Ice_Biome_Scene_Tool>();
            tool.titleContent = new GUIContent("Ice Biome Tool");
        }

#if UNITY_EDITOR
        private void OnEnable() {
            _sceneHeatSources = new Dictionary<Heat_Source, Gizmo_Drawer>();
            _levelBounds = Editor_Value_Holder.instance.LevelBounds;
            _heatSourceColour = Editor_Value_Holder.instance.HeatSourceColour;
        }
#endif
        private void OnDisable() {
            Editor_Value_Holder.instance.LevelBounds = _levelBounds;
            Editor_Value_Holder.instance.HeatSourceColour = _heatSourceColour;
            Editor_Value_Holder.instance.Modify();
            if(_sceneLevelBounds != null) DestroyImmediate(_sceneLevelBounds.gameObject);
            foreach (Gizmo_Drawer drawer in _sceneHeatSources.Values) {
                DestroyImmediate(drawer);
            }
            _sceneHeatSources.Clear();
        }

        private void UpdateHeatSources() {
            foreach(Heat_Source heat in GameObject.FindObjectsByType<Heat_Source>(FindObjectsSortMode.None)) {
                if (_sceneHeatSources.ContainsKey(heat)) {
                    _sceneHeatSources.TryGetValue(heat, out Gizmo_Drawer draw);
                    //if (draw == null) continue;
                    Gizmo_Drawer.GizmoSettings sett = draw.GetSettings();
                    sett.GizmoColour = _heatSourceColour;
                    draw.SetSettings(sett);
                    continue;
                }
                Gizmo_Drawer drawer = heat.gameObject.AddComponent<Gizmo_Drawer>();
                Gizmo_Drawer.GizmoSettings settings = new Gizmo_Drawer.GizmoSettings() { Position = heat.transform.position, GizmoColour = _heatSourceColour, GizmoType = Gizmo_Drawer.EditorGizmo.Sphere, UseOwnPosition = true };

                foreach(Collider coll in heat.gameObject.GetComponents<Collider>()) {
                    if (!coll.isTrigger) continue;
                    if (coll.GetType() != typeof(SphereCollider) && coll.GetType() != typeof(CapsuleCollider)) continue;
                    if(coll.GetType() == typeof(SphereCollider)) {
                        settings.Radius = ((SphereCollider)coll).radius;
                    }
                    if (coll.GetType() == typeof(CapsuleCollider)) settings.Radius = ((CapsuleCollider)coll).radius;
                }
                drawer.SetSettings(settings);
                _sceneHeatSources.Add(heat, drawer);
            }

            foreach(Gizmo_Drawer drawer in _sceneHeatSources.Values) {
                drawer.Toggle(_showHeatSources);
            }

            
        }

        private void OnGUI() { //Known bug: When going from play mode to editor mode, the SceneDrawer object will duplicate for some reason but will have none of the values the actual drawer has, effectively being a random empty object. Still investigating.
            //Gizmos.DrawWireCube(new Vector3(0, 5, 0), new Vector3(10, 10, 10));
            if (GUILayout.Button((_showHeatSources ? "Hide" : "Show") + " All Heat Source Radius")) {
                _showHeatSources = !_showHeatSources;
            }

            if (_showHeatSources) {
                EditorGUI.indentLevel++;
                _heatSourceColour = EditorGUILayout.ColorField("Heat Source Colour", _heatSourceColour);
                EditorGUI.indentLevel--;
            }

            UpdateHeatSources();

            if (GUILayout.Button((_showLevelBounds ? "Hide" : "Show") + " Level Bounds")) {
                _showLevelBounds = !_showLevelBounds;
            }

            if (_showLevelBounds && _sceneLevelBounds != null) {
                EditorGUI.indentLevel++;
                try
                {
                    _levelBounds = EditorGUILayout.Vector3Field("Level Bounds", _levelBounds); //Repaint error message when entering/exiting play mode, need to switch to EditorGui method.
                }
                catch { }
                //_levelBounds = EditorGUI.Vector3Field(position, new GUIContent() { text = "Level Bounds" }, _levelBounds);
                Debug.Log($"Scene level bounds: {_sceneLevelBounds}");
                Gizmo_Drawer.GizmoSettings settings = _sceneLevelBounds.GetSettings();
                _levelOffset = new Vector3(0, _levelBounds.y / 2, 0);
                settings.Size = _levelBounds;
                settings.Offset = _levelOffset;
                _sceneLevelBounds.SetSettings(settings);
                EditorGUI.indentLevel--;
            }

            if (_showLevelBounds && _sceneLevelBounds == null) { // _sceneLevelBounds == null
                Debug.Log("Creating viewer object!");
                GameObject obj = new GameObject();
                obj.transform.position = Vector3.zero;
                obj.name = "[=== SCENE DRAWER ===]";
                Gizmo_Drawer drawer = obj.AddComponent<Gizmo_Drawer>();
                drawer.SetSettings(new Gizmo_Drawer.GizmoSettings() { Size = _levelBounds, Offset = _levelOffset, GizmoType = Gizmo_Drawer.EditorGizmo.Cube, GizmoColour = Color.red });
                _sceneLevelBounds = drawer;
            } else if(_sceneLevelBounds != null && !_showLevelBounds) {
                DestroyImmediate(_sceneLevelBounds.gameObject);
            }

            if (GUILayout.Button((_showGroundSetup ? "Hide" : "Show") + " Ground Setup")){
                _showGroundSetup = !_showGroundSetup;
            }

            if (_showGroundSetup) {
                EditorGUI.indentLevel++;

                _groundPoint01 = (Transform)EditorGUILayout.ObjectField("Ground Point 1", _groundPoint01, typeof(Transform), true);
                _groundPoint02 = (Transform)EditorGUILayout.ObjectField("Ground Point 2", _groundPoint02, typeof(Transform), true);
                if (_materialHolder == null)
                {
                    _materialHolder = GameObject.Find("SaveSystem").GetComponent<Editor_Material_Holder>();
                }

                if (GUILayout.Button("Do Ground Setup")) {
                    Bounds bounds = new Bounds() {
                        min = _groundPoint01.position,
                        max = _groundPoint02.position,
                        center = (_groundPoint01.position + _groundPoint02.position) / 2,
                    };
                    Vector3 pos1 = _groundPoint01.position;
                    Vector3 pos2 = _groundPoint02.position;
                    Vector3 extents = new Vector3((pos1.x + pos2.x) / 2, (pos1.y + pos2.y) / 2, (pos1.z + pos2.z) / 2);
                    Debug.Log($"Extents: {extents} | Center: {(_groundPoint01.position + _groundPoint02.position) / 2}");
                    Debug.Log($"Bounds size: {bounds.size} | Bounds Min: {bounds.min} | Bounds Max: {bounds.max} | Bounds Center: {bounds.center}");
                    Collider[] caught = Physics.OverlapBox(bounds.center, bounds.extents);
                    foreach (Collider c in caught) {
                        if (c.tag != "Fadeable") continue;
                        if (!c.TryGetComponent(out SurfaceMaterial soundMat)) continue;
                        Debug.Log($"Block detected: {c.name}");
                        soundMat.SurfaceType = _materialHolder.GetSoundMaterial(c.gameObject);
                    }
                }
                EditorGUI.indentLevel--;
            }
        }
    }
}