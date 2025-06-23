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
// Date last modified: [19/06/2025]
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
        [SerializeField] private EditorGizmo _gizmoType = EditorGizmo.None;

        private void Start() {
            this.hideFlags = HideFlags.HideInInspector;
        }

        public void SetSettings(GizmoSettings settings) {
            this._cubeOffset = settings.Offset;
            this._cubeSize = settings.Size;
            this._position = settings.Position;
            this._radius = settings.Radius;
            this._gizmoColour = settings.GizmoColour;
            this._gizmoType = settings.GizmoType;
        }

        private void OnDrawGizmos() {

            if (_gizmoType == EditorGizmo.None) {
                return;
            }
            switch (_gizmoType) {
                case EditorGizmo.Cube:
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireCube(_cubeOffset, _cubeSize);
                    break;
                case EditorGizmo.Sphere:
                    Gizmos.color = new Color(1f, 0.2705882f, 0f, 1f);
                    Gizmos.DrawWireSphere(_position, _radius);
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
        }
    }
}