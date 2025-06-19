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
// Date last modified: [16/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

namespace LostRealms.Level.Hazards {

    public class FlameExtinguisher : MonoBehaviour {
        [SerializeField, Tooltip("The forward vector to base the wind direction off.")] private Transform _windDirectionTransform;
        [SerializeField, Range(0f, 200f)] private float _windStrength = 0f;
        private Dictionary<Transform, Flammable_Object_Base> _caughtFlammables;
        private Dictionary<Transform, ConstantForce> _caughtConstants;

        private void Awake() {
            _caughtFlammables = new Dictionary<Transform, Flammable_Object_Base> ();
            _caughtConstants = new Dictionary<Transform, ConstantForce> ();
        }

        private void OnTriggerEnter(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 0);
                return;
            }
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base> ();
            if (flamObj != null) {
                UpdateFlammable(other.transform, 0);
                return;
            }
            if (_windDirectionTransform == null) return;
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            ConstantForce consf = other.transform.AddComponent<ConstantForce>();
            _caughtConstants.Add(other.transform, consf);
            if (!WindCheck(other.transform)) return;
            if (consf == null) return;
            consf.force = _windDirectionTransform.forward * _windStrength;
        }

        private void OnTriggerStay(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            if (_caughtFlammables.ContainsKey(other.transform)) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
            if(flamObj != null) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            _caughtConstants.TryGetValue(other.transform, out ConstantForce consf);
            if (consf == null) return;
            if (!WindCheck(other.transform)) {
                if (consf == null) return;
                consf.force = Vector3.zero;
                return;
            }
            consf.force = _windDirectionTransform.forward * _windStrength;
        }

        private void OnTriggerExit(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 2);
                return;
            }
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
            if(flamObj != null) {
                UpdateFlammable(other.transform, 2);
                return;
            }
            if (_caughtConstants.ContainsKey(other.transform)) {
                _caughtConstants.TryGetValue(other.transform, out ConstantForce consf);
                Destroy(consf);
                _caughtConstants.Remove(other.transform);
            }
        }

        private bool WindCheck(Transform obj) => !Physics.Raycast(obj.position, -_windDirectionTransform.forward, 10f);

        private void UpdateFlammable(Transform other, int updateType = 0) { //0 = enter, 1 = stay, 2 = exit
            Flammable_Object_Base flamObj;
            switch (updateType) {
                case 0:
                    if (_caughtFlammables.ContainsKey(other)) return;
                    flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
                    if (flamObj == null || flamObj.State != FlammableType.Lit) return;
                    flamObj.UpdateState(FlammableType.Unlit);
                    _caughtFlammables.Add(other, flamObj);
                    break;
                case 1:
                    if (!_caughtFlammables.ContainsKey(other)) return;
                    _caughtFlammables.TryGetValue(other, out flamObj);
                    if (flamObj == null || flamObj.State != FlammableType.Lit) return;
                    flamObj.UpdateState(FlammableType.Unlit);
                    break;
                case 2:
                    if (!_caughtFlammables.ContainsKey(other)) return;
                    _caughtFlammables.Remove(other);
                    break;
            }
        }
    }
}