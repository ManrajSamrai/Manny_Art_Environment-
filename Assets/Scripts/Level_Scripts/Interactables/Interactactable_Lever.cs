// -----------------------------------------------------------------------------
// File: [Interactable_Lever]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Class for any lever objects the player must interact with.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public enum Lever_Type {
        Once,
        Toggle,
        Timed
    }

    [System.Serializable]
    public struct Interactable_Switch_Targets {
        [Tooltip("The targets you want to call the Switch method for when the lever is triggered.")] public Switchable_Base[] SwitchTargets;
        [Tooltip("The value to pass to each member in the SwitchTargets list.")] public int ValueToPass;
    }

    public class Interactactable_Lever : Lever_Base, IInteractable {
        [SerializeField] private Transform _leverCrankPivot;
        [SerializeField, Range(0, 30f)] private float _leverAnimateSpeed = 10f;
        private bool _toggled = false;
        private int _animDir = 1; // 1 - Rotate 45 degrees, 2 - -45 degrees
        private Coroutine _animCoroutine;
        private Vector2 _rotationRanges;


        private void Awake() => _rotationRanges = new Vector2(Quaternion.Euler(0, 0, 30).eulerAngles.z, Quaternion.Euler(0, 0, -30).eulerAngles.z);

        public void Interact(Player_item_Handler player) {
            if (_locked) return;
            _locked = true;
            switch (_activationType) {
                case Lever_Type.Once:
                    _toggled = true;
                    int prevDir = _animDir;
                    _animDir = prevDir == 1 ? 2 : 1;
                    TriggerTargets();
                    break;
                case Lever_Type.Toggle:
                    _toggled = !_toggled;
                    TriggerTargets(_toggled);
                    break;
                case Lever_Type.Timed:
                    StartCoroutine(TimedLever());
                    break;
            }
            if (_animCoroutine != null) StopCoroutine(_animCoroutine);
            _animCoroutine = StartCoroutine(AnimateLever());
        }

        protected override void TriggerTargets(bool toggleToPass = true) {
            base.TriggerTargets(toggleToPass);
            _animDir = _animDir == 1 ? 2 : 1;
        }

        private IEnumerator AnimateLever() {
            while (Mathf.Abs((_animDir == 1 ? _rotationRanges.x : _rotationRanges.y) - _leverCrankPivot.rotation.eulerAngles.z) > 0.1f) {
                float num = _animDir == 1 ? _rotationRanges.x : _rotationRanges.y;
                _leverCrankPivot.transform.rotation = Quaternion.Slerp(_leverCrankPivot.rotation, Quaternion.Euler(0, 0, _animDir == 1 ? 30 : -30), _leverAnimateSpeed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            if (_activationType == Lever_Type.Timed) yield break;
            _locked = false;
        }

        private IEnumerator TimedLever() {
            _toggled = true;
            TriggerTargets(_toggled);
            yield return new WaitForSeconds(_timedDelay);
            _toggled = false;
            _locked = false;
            TriggerTargets(_toggled);
            if(_animCoroutine != null) StopCoroutine(_animCoroutine);
            _animCoroutine = StartCoroutine(AnimateLever());
        }
    }
}