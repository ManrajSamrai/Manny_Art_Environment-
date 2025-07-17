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
// Date last modified: [17/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OnOffLever : CoreInputs
{
    [SerializeField] List<GameObject> doors;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool playerCol = false;
    StudioEventEmitter leverSoundEmitter;

    private void Awake()
    {
        leverSoundEmitter = GetComponent<StudioEventEmitter>();
    }
    public void ActivateLever()
    {
        //TO DO: Add lever animation

        //Implementation 1: This simply flips the door's active state
        foreach (GameObject door in doors)
        {
            leverSoundEmitter.Play();
            if (door.activeSelf == true)
            {
                door.SetActive(false);
            }
            else
            {
                door.SetActive(true);
            }
        }

        //Implementation 2: This is a more rigid system that decides, based on what's in each array, what doors to set active or false
/*        switch (flipflop)
        {
            case 0:
                foreach (GameObject door in doors)
                {
                    door.SetActive(false);
                }
                foreach (GameObject door in invertDoors)
                {
                    door.SetActive(true);
                }
                flipflop = 1;
                break;

            case 1:
                foreach (GameObject door in doors) 
                {
                    door.SetActive(true);
                }
                foreach (GameObject door in invertDoors)
                {
                    door.SetActive(false);
                }
                flipflop = 0;
                break;
        }*/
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
