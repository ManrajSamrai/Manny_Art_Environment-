// -----------------------------------------------------------------------------
// File: [Lever_Base]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Base classes that all levers, pressure plates and switches inherit from due to common methods.]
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
    public enum Lever_Type {
        Toggle,
        Continuous,
        Timed,
        Once
    }

    public abstract class Lever_Base : MonoBehaviour {
        [SerializeField, Tooltip("The switchable targets for this switch to target & activate/deactivate as the switch's activation state changes.")] protected Interactable_Switch_Targets[] _activationTargets;
        [HideInInspector, SerializeField, Tooltip("The trigger type for this switch.\nOnce: Will always trigger the same behaviour when activated.\nToggle: Triggers the targeted behaviour differently depending on activation state (weight on/off plate).\nTimed: Triggers behaviour before returning to default behaviour/state after a set delay")] protected Lever_Type _activationType = Lever_Type.Toggle;
        [HideInInspector, SerializeField, Tooltip("How long to wait, in seconds, before the timed switch resets to its default unactivated state."), Range(0f, 5f)] protected float _timedDelay = 2f;
        [HideInInspector, SerializeField, Tooltip("The amount of seconds to wait before calling the switch targets again in a loop."), Range(0.05f, 5f)] protected float _continuousTickRate = 0.5f;
        protected bool _locked = false;
        protected bool _toggled = false;

        protected virtual void TriggerTargets(bool toggleToPass = true) {
            for (int x = 0; x < _activationTargets.Length; x++) {
                for (int y = 0; y < _activationTargets[x].SwitchTargets.Length; y++) {
                    _activationTargets[x].SwitchTargets[y].Switch(this, _activationTargets[x].ValueToPass, toggleToPass);
                }
            }
        }

        protected virtual IEnumerator HandleTimer() {
            _locked = true;
            TriggerTargets(true);
            yield return new WaitForSeconds(_timedDelay);
            TriggerTargets(false);
            _locked = false;
        }

        protected virtual IEnumerator DoContinuousTick(bool toggled) {
            while (gameObject.activeSelf && toggled == _toggled) {
                TriggerTargets(toggled);
                yield return new WaitForSeconds(_continuousTickRate);
            }
        }
    }
}