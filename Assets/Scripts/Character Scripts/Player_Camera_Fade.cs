// -----------------------------------------------------------------------------
// File: [Player_Camera_Fade]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [25/07/2025]
// Description: [Handles fading out any obstructions between the player and the camera.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [25/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.Player {
    public class Player_Camera_Fade : MonoBehaviour {
        [SerializeField] private float _capsuleRadius = 0.5f;
        [SerializeField] private LayerMask _detectionMask;
        [SerializeField] private Shader _targetShader;
        [SerializeField] private Material _replacerMaterial;

        private Camera _mainCamera;
        private List<Renderer> _fadedRenderers;

        private void Awake() {
            _mainCamera = Camera.main;
            _fadedRenderers = new List<Renderer>();
            Collider[] caught = Physics.OverlapSphere(transform.position, 40f, _detectionMask);
            for (int x = 0; x < caught.Length; x++) {
                if (!caught[x].transform.CompareTag("Fadeable")) continue;
                if (!caught[x].TryGetComponent(out Renderer renderer)) continue;
                if (renderer.material.shader != _targetShader) continue;
                _fadedRenderers.Add(renderer);
                //caught[x].gameObject.layer = LayerMask.NameToLayer("Stencil_Removal");
                SetupNewMaterial(renderer);
            }
        }


        private void Update() {
            Vector3 direction = transform.position - _mainCamera.transform.position;
            Collider[] hits = Physics.OverlapBox((transform.position + _mainCamera.transform.position) / 2, new Vector3(_capsuleRadius / 2, _capsuleRadius / 2, direction.magnitude / 2), _mainCamera.transform.localRotation, _detectionMask);
            List<Transform> hitTransforms = new List<Transform>();
            Vector2 cutoutPos = _mainCamera.WorldToViewportPoint(transform.position);

            for (int x = 0; x < hits.Length; x++) {
                hitTransforms.Add(hits[x].transform);
            }

            for (int x = 0; x < _fadedRenderers.Count; x++) {
                if (transform.position.y > _fadedRenderers[x].transform.position.y) {
                    _fadedRenderers[x].material.SetVector("_CutoutPosition", Vector3.zero);
                    continue;
                }
                _fadedRenderers[x].material.SetVector("_CutoutPosition", hitTransforms.Contains(_fadedRenderers[x].transform) ? cutoutPos : Vector3.zero);
            }
        }

        private void SetupNewMaterial(Renderer renderer) {
            Material oldMat = renderer.material;
            renderer.material = _replacerMaterial;
            renderer.material.SetTexture("_MainTex", oldMat.GetTexture("_BaseMap"));
            renderer.material.SetColor("_BaseColour", oldMat.GetColor("_BaseColor"));
            renderer.material.SetTexture("_EmissionTex", oldMat.GetTexture("_EmissionMap"));
            renderer.material.SetFloat("_Smoothness", oldMat.GetFloat("_Smoothness"));
            renderer.material.SetFloat("_Metallic", oldMat.GetFloat("_Metallic"));
            renderer.material.SetFloat("_CutoutSize", 0.1f);
            renderer.material.SetFloat("_FalloffSize", 0.08f);
        }
    }
}