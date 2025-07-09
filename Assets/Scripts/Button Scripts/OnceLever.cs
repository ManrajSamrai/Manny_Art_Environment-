// -----------------------------------------------------------------------------
// File: [OnceLever]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [09/06/25]
// Description: [a lever that only needs to be activated once]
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
using UnityEngine.Rendering;

public class OnceLever : MonoBehaviour
{
    [SerializeField] List<GameObject> _doors;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool _playerCol = false;
    StudioEventEmitter _onceLeverEmitter;

    void Awake() 
    {
        _onceLeverEmitter = gameObject.GetComponent<StudioEventEmitter>();
    }
    public void ActivateLever()
    {
        //TO DO: Add lever animation

        //Implementation 1: This simply flips the door's active state
        foreach (GameObject door in _doors)
        {
            door.SetActive(false);
            PlayLeverSound();


        }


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
        if (playerCol)
        {
            ActivateLever();
        }
    }*/

  private void Update()
  {
        if (_playerCol == true && Input.GetKeyDown(KeyCode.L))
        {
            ActivateLever();
        }
  }

  private void PlayLeverSound() 
  {
        if (_onceLeverEmitter != null) 
        {
            _onceLeverEmitter.Play();
        }  
    
  }
}
