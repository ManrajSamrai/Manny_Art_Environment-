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
// Date last modified: [09/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using System.Collections.Generic;
using UnityEngine;

public class OnOffLever : MonoBehaviour
{
    [SerializeField] List<GameObject> doors;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool _playerCol = false;
    StudioEventEmitter _leverSoundEmitter;

    private void Awake()
    {
        _leverSoundEmitter = GetComponent<StudioEventEmitter>();
    }
    public void ActivateLever()
    {
        //TO DO: Add lever animation

        //Implementation 1: This simply flips the door's active state
        foreach (GameObject door in doors)
        {
            PlayLeverSound();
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
            _playerCol = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _playerCol = false;
        }
    }

    /*public void OnActivate()
    {
        if (_playerCol)
        {
            ActivateLever();
        }
    }*/

  private void Update()
  {
        if (_playerCol && Input.GetKeyDown(KeyCode.L))
        {
            ActivateLever();
        }
  }

    void PlayLeverSound() 
    {
        if (_leverSoundEmitter != null) 
        {
            _leverSoundEmitter.Play();
        }
    }
}
