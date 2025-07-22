// -----------------------------------------------------------------------------
// File: [Heat_Source]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Objects that mitigate the cold mechanic on the Cold_Counter component. (Torches/Braziers)]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level.Hazards;
using UnityEngine;

namespace LostRealms.Level {
    public class Heat_Source : MonoBehaviour {
        [SerializeField, Range(0, 100)] private int _coldDecreaseAmount = 1;
        [SerializeField, Range(0f, 2f)] private float _decreaseInterval = 0.25f;
        [SerializeField] private Cold_Counter _coldCounter;
        [SerializeField] private Lit_Flammable_Object _flammableState;
        [SerializeField] private Transform _respawnLocation;

        private void Start() {
            if(_flammableState == null) _flammableState = GetComponent<Lit_Flammable_Object>();
            _flammableState.OnStateUpdate += OnSourceLit;
            if (Cold_Counter.Instance == null) {
                Debug.Log("No cold counter found, disabling heat source component");
                this.enabled = false;
            } else {
                _coldCounter = Cold_Counter.Instance;
            }
        }

        private void OnSourceLit(FlammableType type) {
            if (type != FlammableType.Lit) return;
            _coldCounter.UpdateRespawnLocation(_respawnLocation);
        }

        private void OnTriggerEnter(Collider other) {
            if (!this.enabled) return;
            if (_flammableState.State != FlammableType.Lit) return;
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.BeginHeat(_coldDecreaseAmount, _decreaseInterval);
            _coldCounter.UpdateRespawnLocation(_respawnLocation);
        }

        private void OnTriggerStay(Collider other) {
            if (!this.enabled) return;
            if (_flammableState.State != FlammableType.Lit) return;
            if (!other.gameObject.CompareTag("Player")) return;
            if (_coldCounter.IsHeatingUp) return;
            _coldCounter.BeginHeat(_coldDecreaseAmount, _decreaseInterval);
            _coldCounter.UpdateRespawnLocation(_respawnLocation);
        }

        private void OnTriggerExit(Collider other) {
            if (!this.enabled) return;
            if (_flammableState.State != FlammableType.Lit) return;
            if (!other.gameObject.CompareTag("Player")) return;
            _coldCounter.EndHeat();
        }

        private void OnDisable() {
            _flammableState.OnStateUpdate -= OnSourceLit;
        }
    }
}