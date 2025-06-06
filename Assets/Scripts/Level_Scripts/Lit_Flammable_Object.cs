// -----------------------------------------------------------------------------
// File: [List_Flammable_Object]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [04/06/2025]
// Description: [Any objects that can be lit/unlit.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [06/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level {
    public class Lit_Flammable_Object : Flammable_Object_Base {
        [SerializeField, Range(0, 2f)] private float _litCheckRadius = 1f;
        [SerializeField] private GameObject[] _lightSources;
        public Action<FlammableType> OnStateUpdate;
        private InputSystem_Actions _input;
        

        private void Start() {
            if (transform.parent == null || !transform.parent.CompareTag("Player")) return;
            _input = new InputSystem_Actions();
            _input.Enable();
            _input.Player.Interact.started += OnInteract;
        }

        private void OnInteract(InputAction.CallbackContext context) {
            Collider[] caught = Physics.OverlapSphere(transform.position, _litCheckRadius);
            if (caught.Length < 1) return;
            if (State == FlammableType.Unlit) {
                foreach (Collider coll in caught) {
                    if (!coll.gameObject.CompareTag("Flammable")) continue;
                    if (coll.gameObject == gameObject) continue;
                    Flammable_Object_Base flamObj = coll.gameObject.GetComponentInParent<Flammable_Object_Base>();
                    if (flamObj.State != FlammableType.Lit) continue;
                    UpdateState(FlammableType.Lit);
                    break;
                }
            } else if (State == FlammableType.Lit) {
                foreach (Collider coll in caught) {
                    if (!coll.gameObject.CompareTag("Flammable")) continue;
                    if (coll.gameObject == gameObject) continue;
                    Flammable_Object_Base flamObj = coll.gameObject.GetComponentInParent<Flammable_Object_Base>();
                    if (flamObj.State != FlammableType.Unlit) continue;
                    flamObj.UpdateState(FlammableType.Lit);
                    break;
                }
            }
        }

        public override void UpdateState(FlammableType newState) {
            State = newState;
            OnStateUpdate?.Invoke(newState);
            switch (State) {
                case FlammableType.Lit:
                    //Light up area
                    foreach(GameObject obj in _lightSources) {
                        obj.SetActive(true);
                    }
                    break;
                case FlammableType.Unlit:
                    //Remove light sources
                    foreach(GameObject obj in _lightSources) {
                        obj.SetActive(false);
                    }
                    break;
            }
        }

        private void OnDrawGizmosSelected() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _litCheckRadius);
        }

        private void OnDisable() {
            if (_input == null) return;
            _input.Disable();
        }

        private void OnEnable() {
            if (_input == null) return;
            _input.Enable();
        }
    }
}