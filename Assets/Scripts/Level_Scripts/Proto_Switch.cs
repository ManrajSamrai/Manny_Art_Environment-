// -----------------------------------------------------------------------------
// File: [Proto_Switch]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Simple trigger for testing the switch for platforms]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level {
    public class Proto_Switch : MonoBehaviour {
        [SerializeField] private Moving_Platform _switchTarget;
        [SerializeField] private uint _targetSwitchType; 

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if (_switchTarget._currentSwitchType == _targetSwitchType) return;
            _switchTarget.Switch(_targetSwitchType);
        }
    }
}