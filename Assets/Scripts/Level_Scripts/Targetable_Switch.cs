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
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

namespace LostRealms.Level {
    public class Targetable_Switch : Lever_Base, ITargetTriggerable {
        private bool _toggle = false;

        public void Trigger(object item) {
            if (_locked) return;

            switch (_activationType) {
                case Lever_Type.Once:
                    TriggerTargets();
                    break;
                case Lever_Type.Toggle:
                    _toggle = !_toggle;
                    TriggerTargets(_toggle);
                    break;
                case Lever_Type.Timed:
                    StartCoroutine(HandleTimer());
                    break;
            }
        }
    }
}