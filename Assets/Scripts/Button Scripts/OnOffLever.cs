// -----------------------------------------------------------------------------
// File: [OnOffLever]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub, Alex Costin]
// Created: [02/06/25]
// Description: [a general purpose lever]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level.ButtonsAndLevers
{
    public class OnOffLever : CoreInputs
    {
        [SerializeField] protected List<GameObject> doors;
        //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
        bool playerCol = false;
        protected StudioEventEmitter leverSoundEmitter;

        protected virtual void Awake()
        {
            leverSoundEmitter = GetComponent<StudioEventEmitter>();
        }
        public virtual void ActivateLever()
        {
            leverSoundEmitter.Play();
            //TO DO: Add lever animation

            ActivateDoors();
        }

        protected void ActivateDoors()
        {
            foreach (GameObject door in doors)
            {
                door.SetActive(door.activeSelf ? false : true);
            }
        }
        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                playerCol = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                playerCol = false;
            }
        }

        /*public void OnActivate()
        {
            if (playerCol)
            {
                ActivateLever();
            }
        }*/

        protected override void OnInteract(InputAction.CallbackContext context)
        {
            if (playerCol)
            {
                ActivateLever();
            }
        }
    }
}
