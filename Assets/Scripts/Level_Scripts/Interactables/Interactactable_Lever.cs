// -----------------------------------------------------------------------------
// File: [Interactable_Lever]
// Author: [Jake Finney]
// Contributors: [Jake Finney, Alex Costin] 
// Created: [23/06/2025]
// Description: [Class for any lever objects the player must interact with.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
//
// Date last modified: [25/07/2025] 
// Last modified by: [Alex Costin] 
//
// Contribution: [Alex Costin did sfx] 
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections;
using UnityEngine;
using FMODUnity;

namespace LostRealms.Level
{

    [System.Serializable]
    public struct Interactable_Switch_Targets
    {
        [Tooltip("The targets you want to call the Switch method for when the lever is triggered.")] public Switchable_Base[] SwitchTargets;
        [Tooltip("The value to pass to each member in the SwitchTargets list.")] public int ValueToPass;
    }

    public class Interactactable_Lever : Lever_Base, IInteractable
    {
        [SerializeField] private Transform _leverCrankPivot;
        [SerializeField, Range(0, 30f)] private float _leverAnimateSpeed = 10f;
        private int _animDir = 1; // 1 - Rotate 45 degrees, 2 - -45 degrees
        private Coroutine _animCoroutine;
        private Vector2 _rotationRanges;

        StudioEventEmitter _interactSound;


        private void Awake()
        {
            _interactSound = GetComponent<StudioEventEmitter>();
            _rotationRanges = new Vector2(Quaternion.Euler(0, 0, 30).eulerAngles.z, Quaternion.Euler(0, 0, -30).eulerAngles.z);
        }

        public void Interact(Player_item_Handler player)
        {
            if (_locked) return;
            PlayLeverSound();
            _locked = true;
            _toggled = !_toggled;
            switch (_activationType)
            {
                case Lever_Type.Toggle:
                    TriggerTargets(_toggled);
                    break;
                case Lever_Type.Continuous:

                    StartCoroutine(DoContinuousTick(_toggled));
                    break;
                case Lever_Type.Timed:
                    StartCoroutine(TimedLever());
                    break;
                case Lever_Type.Once:
                    TriggerTargets(true);
                    break;
            }
            if (_animCoroutine != null) StopCoroutine(_animCoroutine);
            _animCoroutine = StartCoroutine(AnimateLever());
        }

        protected override void TriggerTargets(bool toggleToPass = true)
        {
            base.TriggerTargets(toggleToPass);
        }

        private IEnumerator AnimateLever()
        {

            _animDir = _animDir == 1 ? 2 : 1;
            while (Mathf.Abs((_animDir == 1 ? _rotationRanges.x : _rotationRanges.y) - _leverCrankPivot.rotation.eulerAngles.z) > 0.1f)
            {
                float num = _animDir == 1 ? _rotationRanges.x : _rotationRanges.y;
                _leverCrankPivot.transform.rotation = Quaternion.Slerp(_leverCrankPivot.rotation, Quaternion.Euler(0, 0, _animDir == 1 ? 30 : -30), _leverAnimateSpeed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            if (_activationType == Lever_Type.Timed) yield break;
            _locked = false;
        }

        private IEnumerator TimedLever()
        {
            TriggerTargets(_toggled);
            yield return new WaitForSeconds(_timedDelay);
            _locked = false;
            TriggerTargets(_toggled);
            if (_animCoroutine != null) StopCoroutine(_animCoroutine);
            _animCoroutine = StartCoroutine(AnimateLever());
        }


        // plays lever sound based on if the null check is not met
        void PlayLeverSound()
        {
            if (_interactSound == null) { return; }
            try {
                _interactSound.Play();
            }catch(System.Exception e) {
                Debug.LogWarning($"FMOD Error Caught! Exception: {e.Message}");
            }
        }


    }
}