

// -----------------------------------------------------------------------------
// File: [Pressure_Plate]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Class for pressureplates that trigger Switchable_Base components depending on weight presence.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: [22/07/2025]
// Last modified by: [Jake Finney]
//
=======
// Date last modified: [25/07/2025] 
// Last modified by: [Alex Costin] 
// 
// Contribution: [Alex Costin did sfx] 
>>>>>>> Production
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level
{
    public class Pressure_Plate : Lever_Base
    {

        [SerializeField, Range(1, 5), Tooltip("How many objects need to be on the pressure plate for it to activate/trigger.")] private int _weightRequired = 1;
        private int _weightPresent = 0;
<<<<<<< HEAD

        private void OnTriggerEnter(Collider other) {
=======

        StudioEventEmitter _interactSound;

        private void Awake()
        {
            _interactSound = GetComponent<StudioEventEmitter>();
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayPlateSound();
>>>>>>> Production
            //Weight present increase
            if (other.isTrigger) return;
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            _weightPresent++;
            UpdateWeight();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.isTrigger) return;
            //Weight removed decrease
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            _weightPresent--;
            UpdateWeight();
        }

        private void UpdateWeight()
        {
            if (_locked) return;
            _toggled = _weightPresent >= _weightRequired;
            switch (_activationType)
            {
                case Lever_Type.Toggle:
                    TriggerTargets(_toggled);
                    break;
                case Lever_Type.Continuous:
                    StartCoroutine(DoContinuousTick(_toggled));
                    break;
                case Lever_Type.Timed:
                    if (_toggled) StartCoroutine(HandleTimer());
                    break;
                case Lever_Type.Once:
                    TriggerTargets(true);
                    break;
            }
        }

<<<<<<< HEAD
=======
        // play the plate pressed sound based on the null check not being met
        void PlayPlateSound()
        {
            if (_interactSound == null) { return; }
            _interactSound.Play();

        }

>>>>>>> Production
    }
}