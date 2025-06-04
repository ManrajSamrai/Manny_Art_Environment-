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
// Date last modified: [04/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.Level.Hazards {

    public class FlameExtinguisher : MonoBehaviour {
        private Dictionary<Transform, Flammable_Object_Base> _caughtFlammables;

        private void Awake() {
            _caughtFlammables = new Dictionary<Transform, Flammable_Object_Base> ();
        }

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Flammable") || _caughtFlammables.ContainsKey(other.transform)) return;
            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
            if(flamObj == null || flamObj.State != FlammableType.Lit) return;
            Debug.LogWarning("Flammable object entered zone!");
            flamObj.UpdateState(FlammableType.Unlit);
            _caughtFlammables.Add(other.transform, flamObj);
        }

        private void OnTriggerStay(Collider other) {
            if (!other.gameObject.CompareTag("Flammable") || !_caughtFlammables.ContainsKey(other.transform)) return;
            _caughtFlammables.TryGetValue(other.transform, out Flammable_Object_Base flamObj);
            if (flamObj == null || flamObj.State != FlammableType.Lit) return;
            flamObj.UpdateState(FlammableType.Unlit);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Flammable") || !_caughtFlammables.ContainsKey(other.transform)) return;
            _caughtFlammables.Remove(other.transform);
        }
    }
}