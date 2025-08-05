// -----------------------------------------------------------------------------
// File: [Brazier_Switch]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Switch that triggers attached Switchable_Base behaviours when the attached object changes between lit and unlit.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [26/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    [RequireComponent(typeof(Lit_Flammable_Object))]
    public class Brazier_Switch : Lever_Base {
        [SerializeField] private Lit_Flammable_Object _flammableComponent;


        private void OnEnable() {
            if (_flammableComponent == null) _flammableComponent = GetComponent<Lit_Flammable_Object>();
            _flammableComponent.OnStateUpdate += OnStateUpdated;
        }

        private void OnStateUpdated(FlammableType state) {
            if (_locked) return;
            _toggled = state == FlammableType.Lit;
            switch (_activationType) {
                case Lever_Type.Toggle:
                    TriggerTargets(_toggled);
                    break;
                case Lever_Type.Continuous:
                    StartCoroutine(DoContinuousTick(_toggled));
                    break;
                case Lever_Type.Timed:
                    if (!_toggled) break;
                    StartCoroutine(DoTimer());
                    break;
                case Lever_Type.Once:
                    TriggerTargets(true);
                    break;
            }
        }

        private IEnumerator DoTimer() {
            float currentTime = 0;
            _locked = true;
            TriggerTargets(true);
            while (currentTime < _timedDelay) {
                if (_flammableComponent.State != FlammableType.Lit) break;
                currentTime += 0.2f;
                yield return new WaitForSeconds(0.2f);
            }
            _flammableComponent.UpdateState(FlammableType.Unlit);
            TriggerTargets(false);
            _locked = false;
        }

        private void OnDisable() {
            _flammableComponent.OnStateUpdate -= OnStateUpdated;
            _flammableComponent.PlayHeatSound(false);
        }

    }
}