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
// Date last modified: [06/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level.Hazards {
    public class Cold_Zone : MonoBehaviour {
        [SerializeField, Min(1)] private int _coldBuildUpAmount = 1;
        [SerializeField, Range(0f, 2f)] private float _buildUpInterval = 0.5f;
        [SerializeField] private Cold_Counter _coldCounter;

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            Debug.Log($"Starting cold buildup! Name: {transform.name}");
            _coldCounter.BeginCold(_coldBuildUpAmount, _buildUpInterval);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.EndCold();
        }
    }
}