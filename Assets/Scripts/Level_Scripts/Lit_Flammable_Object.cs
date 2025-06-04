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
// Date last modified: [04/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level {
    public class Lit_Flammable_Object : Flammable_Object_Base {
        [SerializeField] private float _litCheckRadius = 5f;
        [SerializeField] private GameObject[] _lightSources;
        private InputSystem_Actions _input;
        [SerializeField] private InputActionReference _interactReference;
        

        private void Start() {
            if (_interactReference == null) return;
            _interactReference.action.Enable();
            _interactReference.action.canceled += OnInteract;
        }

        private void OnInteract(InputAction.CallbackContext context) {
            if (State != FlammableType.Unlit) return;
            Collider[] caught = Physics.OverlapSphere(transform.position, _litCheckRadius);
            if (caught.Length < 1) return;
            foreach (Collider coll in caught) {
                if (!coll.gameObject.CompareTag("Flammable")) continue;
                if (coll.gameObject == gameObject) continue;
                Flammable_Object_Base flamObj = coll.gameObject.GetComponentInParent<Flammable_Object_Base>();
                if (flamObj.State != FlammableType.Lit) continue;
                UpdateState(FlammableType.Lit);
                break;
            }
        }

        public override void UpdateState(FlammableType newState) {
            State = newState;
            switch (State) {
                case FlammableType.Lit:
                    //Light up area
                    Debug.LogWarning("Torch lit! :D");
                    foreach(GameObject obj in _lightSources) {
                        obj.SetActive(true);
                    }
                    break;
                case FlammableType.Unlit:
                    //Remove light sources
                    Debug.LogWarning("Torch unlit! D:");
                    foreach(GameObject obj in _lightSources) {
                        obj.SetActive(false);
                    }
                    break;
            }
        }
    }
}