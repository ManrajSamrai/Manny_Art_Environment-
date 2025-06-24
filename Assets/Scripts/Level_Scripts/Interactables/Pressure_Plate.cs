// -----------------------------------------------------------------------------
// File: [Pressure_Plate]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Class for pressureplates that trigger Switchable_Base components depending on weight presence.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public class Pressure_Plate : Lever_Base {

        [SerializeField, Range(1, 5), Tooltip("How many objects need to be on the pressure plate for it to activate/trigger.")] private int _weightRequired = 1;
        private int _weightPresent = 0;

        private void OnTriggerEnter(Collider other) {
            //Weight present increase
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            Debug.Log("Updated weight!");
            _weightPresent++;
            UpdateWeight();
        }

        private void OnTriggerExit(Collider other) {
            //Weight removed decrease
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            _weightPresent--;
            UpdateWeight();
        }

        private void UpdateWeight() {
            if (_locked) return;
            switch (_activationType) {
                case Lever_Type.Once:
                    TriggerTargets();
                    break;
                case Lever_Type.Toggle:
                    TriggerTargets(_weightPresent >= _weightRequired);
                    break;
                case Lever_Type.Timed:
                    if (_weightPresent >= _weightRequired) StartCoroutine(HandleTimer());
                    break;
            }
        }

    }
}