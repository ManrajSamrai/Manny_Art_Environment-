// -----------------------------------------------------------------------------
// File: [Targetable_Switch]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Switches than can be activated by being hit by a thrown item.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [26/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using UnityEngine;

namespace LostRealms.Level {
    public class Targetable_Switch : Lever_Base, ITargetTriggerable {

        public void Trigger(object item) {
            if (_locked) return;
            _toggled = !_toggled;
            switch (_activationType) {
                case Lever_Type.Toggle:
                    TriggerTargets(_toggled);
                    break;
                case Lever_Type.Continuous:
                    StartCoroutine(DoContinuousTick(_toggled));
                    break;
                case Lever_Type.Timed:
                    StartCoroutine(HandleTimer());
                    break;
                case Lever_Type.Once:
                    TriggerTargets(true);
                    break;
            }
        }
    }
}