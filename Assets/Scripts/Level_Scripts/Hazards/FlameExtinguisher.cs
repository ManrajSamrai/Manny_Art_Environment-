// -----------------------------------------------------------------------------
// File: [FlameExtinguisher]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [04/06/2025]
// Description: [Objects that extinguish any lit objects.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [10/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.Level.Hazards {

    public class FlameExtinguisher : MonoBehaviour {
        [SerializeField, Tooltip("The forward vector to base the wind direction off.")] private Transform _windDirectionTransform;
        [SerializeField, Range(0f, 25f)] private float _windStrength = 0f;
        private Dictionary<Transform, Flammable_Object_Base> _caughtFlammables;
        private Dictionary<Transform, Rigidbody> _caughtRigidbodies;
        private Rigidbody_Player_Controller _caughtPlayer;

        private void Awake() {
            _caughtFlammables = new Dictionary<Transform, Flammable_Object_Base> ();
            _caughtRigidbodies = new Dictionary<Transform, Rigidbody> ();
        }

        private void OnTriggerEnter(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 0);
                return;
            }
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb == null || _windDirectionTransform == null) return;
            _caughtRigidbodies.Add(other.transform, rb);
            if (other.transform.CompareTag("Player")) {
                _caughtPlayer = other.transform.GetComponent<Rigidbody_Player_Controller>();
            }
            if (!WindCheck(other.transform)) return;
            rb.AddForce(_windDirectionTransform.forward * _windStrength, ForceMode.Impulse);
        }

        private void OnTriggerStay(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            if (other.transform.CompareTag("Player") && _caughtPlayer == null) {
                _caughtPlayer = other.transform.GetComponent<Rigidbody_Player_Controller>();
            }
            if (!_caughtRigidbodies.ContainsKey(other.transform) || !WindCheck(other.transform)) return;
            _caughtRigidbodies.TryGetValue(other.transform, out Rigidbody rb);
            if (rb == null) return;
            if (other.transform.CompareTag("Player") && !_caughtPlayer.ControlsFrozen) _caughtPlayer.FreezeControls();
            rb.AddForce(_windDirectionTransform.forward * _windStrength, ForceMode.Impulse);
        }

        private void OnTriggerExit(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 2);
                return;
            }
            if (other.transform.CompareTag("Player")) {
                other.transform.GetComponent<Rigidbody_Player_Controller>().ResumeControls();
            }
            if (_caughtRigidbodies.ContainsKey(other.transform)) _caughtRigidbodies.Remove(other.transform);
        }

        private bool WindCheck(Transform obj) => !Physics.Raycast(obj.position, -_windDirectionTransform.forward, 10f);

        private void UpdateFlammable(Transform other, int updateType = 0) { //0 = enter, 1 = stay, 2 = exit
            Flammable_Object_Base flamObj;
            switch (updateType) {
                case 0:
                    if (!other.gameObject.CompareTag("Flammable") || _caughtFlammables.ContainsKey(other)) return;
                    flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
                    if (flamObj == null || flamObj.State != FlammableType.Lit) return;
                    flamObj.UpdateState(FlammableType.Unlit);
                    _caughtFlammables.Add(other, flamObj);
                    break;
                case 1:
                    if (!other.gameObject.CompareTag("Flammable") || !_caughtFlammables.ContainsKey(other)) return;
                    _caughtFlammables.TryGetValue(other, out flamObj);
                    if (flamObj == null || flamObj.State != FlammableType.Lit) return;
                    flamObj.UpdateState(FlammableType.Unlit);
                    break;
                case 2:
                    if (!other.gameObject.CompareTag("Flammable") || !_caughtFlammables.ContainsKey(other)) return;
                    _caughtFlammables.Remove(other);
                    break;
            }
        }
    }
}