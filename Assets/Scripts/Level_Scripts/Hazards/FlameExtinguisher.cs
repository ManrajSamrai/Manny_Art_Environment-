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
// Date last modified: [19/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.Level.Hazards {

    public class FlameExtinguisher : MonoBehaviour {
        [SerializeField, Tooltip("Toggles the wind behaviour on/off in this zone.")] private bool _isWindZone = false;
        [SerializeField, Tooltip("The forward vector to base the wind direction off.")] private Transform _windDirectionTransform;
        [SerializeField, Range(0f, 1f), Tooltip("The multiplier to apply to the player's speed when moving against the wind's direction. 1 = No change, moves at 100% speed. 0.5 = Moves 50% slower.")] private float _slowedMultiplier = 0.8f;
        [SerializeField, Range(0f, 2f), Tooltip("The multiplier to apply to the player's speed whewn moving with the wind's direction. 1 = No Change, 1.5 = 50% faster.")] private float _speedUpMultiplier = 1.3f;
        [SerializeField] private LayerMask _detectionLayers;
        private Dictionary<Transform, Flammable_Object_Base> _caughtFlammables;
        private Rigidbody_Player_Controller _caughtPlayer = null;
        private bool _appliedExternal = false;

        private void Awake() {
            _caughtFlammables = new Dictionary<Transform, Flammable_Object_Base> ();
        }

        private void OnTriggerEnter(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 0);
                return;
            }
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base> ();
            if (flamObj != null) {
                if (WindCheck(other.transform)) UpdateFlammable(other.transform, 0);
                if (!_caughtFlammables.ContainsKey(other.transform)) _caughtFlammables.Add(other.transform, flamObj);
                return;
            }
            if (_windDirectionTransform == null || !_isWindZone) return;
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            if (other.transform.CompareTag("Player")) {
                _caughtPlayer = other.transform.GetComponent<Rigidbody_Player_Controller>();
            }
            if (!WindCheck(other.transform) || _caughtPlayer == null) return;
            _caughtPlayer.MovementSpeed = _caughtPlayer.BaseSpeed * (FacingWind(_caughtPlayer.transform.forward) ? _slowedMultiplier : _speedUpMultiplier);
        }

        private void OnTriggerStay(Collider other) {
            if (other.gameObject.CompareTag("Flammable")) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            if (_caughtFlammables.ContainsKey(other.transform) && WindCheck(other.transform)) {
                UpdateFlammable(other.transform, 1);
                return;
            }
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
            if(flamObj != null && WindCheck(other.transform)) {
                
                UpdateFlammable(other.transform, 1);
                return;
            }
            if (!_isWindZone) return;
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            if (!WindCheck(other.transform)) {
                if(_caughtPlayer != null && other.transform.CompareTag("Player")) {
                    _caughtPlayer.ResetMovementSpeed();
                }
                return;
            }
            if(other.gameObject.CompareTag("Player") && _caughtPlayer != null && !_appliedExternal) {
                _caughtPlayer.MovementSpeed = _caughtPlayer.BaseSpeed * (FacingWind(_caughtPlayer.transform.forward) ? _slowedMultiplier : _speedUpMultiplier);
            }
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
            if(other.transform.CompareTag("Player") && _caughtPlayer != null) {
                _caughtPlayer.AddExternalForce(Vector3.zero, true);
                _caughtPlayer.ResetMovementSpeed();
                _appliedExternal = false;
            }
        }

        private bool WindCheck(Transform obj) => !Physics.Raycast(obj.position, -transform.forward, 3f, _detectionLayers);

        private bool FacingWind(Vector3 forward) => Vector3.Dot(transform.forward, forward) <= 0.3f;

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