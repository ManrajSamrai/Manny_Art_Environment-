// -----------------------------------------------------------------------------
// File: [Cold_Zone]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Zones that increase the cold counter when the player enters them.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level.Hazards {
    public class Cold_Zone : MonoBehaviour {
        [SerializeField, Min(1)] private uint _coldBuildUpAmount = 1;
        [SerializeField, Min(0)] private float _buildUpInterval = 0.5f;
        [SerializeField] private Cold_Counter _coldCounter;

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.BeginCold(_coldBuildUpAmount, _buildUpInterval);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.EndCold();
        }
    }
}