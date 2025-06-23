// -----------------------------------------------------------------------------
// File: [Cold_Zone]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Simple editor script to display debug information in the inspector.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [20/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level.Hazards {
    public class Cold_Zone : MonoBehaviour {
        [SerializeField, Range(1, 50)] private int _coldBuildUpAmount = 1;
        [SerializeField, Range(0f, 2f)] private float _buildUpInterval = 0.5f;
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