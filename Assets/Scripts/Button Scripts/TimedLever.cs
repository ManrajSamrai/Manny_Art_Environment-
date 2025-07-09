// -----------------------------------------------------------------------------
// File: [TimedLever]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [09/06/25]
// Description: [a  lever that actvates a timer]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TimedLever : MonoBehaviour
{
    [SerializeField] GameObject _timedDoor;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool _playerCol = false;

    [SerializeField] float _doorTime;
    float _leverTimer;
    StudioEventEmitter _leverSoundEmitter;

    private void Awake()
    {
        _leverSoundEmitter = GetComponent<StudioEventEmitter>();
    }


    public void ActivateLever()
    {
        PlayLeverSound();
        //TO DO: Add lever animation
        _leverTimer = Time.time + _doorTime;

        if (_leverTimer >= Time.time)
        {
            
            _timedDoor.SetActive(false);
            return;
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

        if (_leverTimer < Time.time)
        {
            _timedDoor.SetActive(true);
            Debug.Log((int)_doorTime);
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
