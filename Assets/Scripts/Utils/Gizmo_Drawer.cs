// -----------------------------------------------------------------------------
// File: [Gizmo_Drawer]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [19/06/2025]
// Description: [A helper class to draw gizmos in the scene view from the Ice Biome Scene Tool without doing awkward workarounds.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [21/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.CustomEditors {
    [ExecuteInEditMode]
    public class Gizmo_Drawer : MonoBehaviour {
        //Cube settings
        private Vector3 _cubeSize;
        private Vector3 _cubeOffset;

        //Sphere settings
        private Vector3 _position;
        private float _radius;

        //General settings
        private Color _gizmoColour;
        private EditorGizmo _gizmoType = EditorGizmo.None;
        private bool _enabled = true;
        private bool _useOwnPosition = false;
        private GizmoSettings _settings;

        private void Start() {
            foreach(Gizmo_Drawer draw in GetComponents<Gizmo_Drawer>()) {
                if (draw == this) continue;
                DestroyImmediate(draw);
            }
            this.hideFlags = HideFlags.HideInInspector;
            //this.hideFlags = HideFlags.HideInHierarchy;
        }

        public GizmoSettings GetSettings() => _settings;

        public void SetSettings(GizmoSettings settings) {
            this._cubeOffset = settings.Offset;
            this._cubeSize = settings.Size;
            this._position = settings.Position;
            this._radius = settings.Radius;
            this._gizmoColour = settings.GizmoColour;
            this._gizmoType = settings.GizmoType;
            this._useOwnPosition = settings.UseOwnPosition;

            this._settings = settings;
        }

        public void Toggle() {
            _enabled = !_enabled;
        }

        public void Toggle(bool forceValue) {
            _enabled = forceValue;
        }

        private void OnDrawGizmos() {

            if (_gizmoType == EditorGizmo.None || !_enabled) {
                return;
            }
            Gizmos.color = _gizmoColour;
            switch (_gizmoType) {
                case EditorGizmo.Cube:
                    Gizmos.DrawWireCube(_cubeOffset, _cubeSize);
                    break;
                case EditorGizmo.Sphere:
                    Gizmos.DrawWireSphere(_useOwnPosition ? transform.position : _position, _radius);
                    break;
            }
        }

        public enum EditorGizmo {
            None,
            Cube,
            Sphere
        }

        public struct GizmoSettings {
            public Vector3 Size;
            public Vector3 Offset;
            public Vector3 Position;
            public float Radius;
            public Color GizmoColour;
            public EditorGizmo GizmoType;
            public bool UseOwnPosition;
        }
    }
}