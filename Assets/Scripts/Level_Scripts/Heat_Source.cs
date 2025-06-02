// -----------------------------------------------------------------------------
// File: [Heat_Source]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Objects that mitigate the cold mechanic on the Cold_Counter component. (Torches/Braziers)]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level.Hazards;
using UnityEngine;

namespace LostRealms.Level {
    public class Heat_Source : MonoBehaviour {
        [SerializeField] private uint _coldDecreaseAmount = 1;
        [SerializeField] private float _decreaseInterval = 0.25f;
        [SerializeField] private Cold_Counter _coldCounter;

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.BeginHeat(_coldDecreaseAmount, _decreaseInterval);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.EndHeat();
        }
    }
}