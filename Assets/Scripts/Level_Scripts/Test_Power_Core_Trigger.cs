// -----------------------------------------------------------------------------
// File: [Switchable_Base]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [13/06/2025]
// Description: [Basic testing class for the power core mechanic to showcase interaction with puzzles]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [13/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level {
    public class Test_Power_Core_Trigger : Switchable_Base {
        [SerializeField] private int _stationsRequired = 2;
        [SerializeField] private MeshRenderer _renderer;
        [SerializeField] private Collider _collider;
        private float _currentStations = 0;
        public override void Switch(object switcher, bool enabled = true) {
            _currentStations += enabled ? 1 : -1;
            _currentStations = Mathf.Clamp(_currentStations, 0, _stationsRequired);
            Toggle();
        }

        private void Toggle() {
            _renderer.enabled = _currentStations != _stationsRequired;
            _collider.enabled = _currentStations != _stationsRequired;
        }
    }
}