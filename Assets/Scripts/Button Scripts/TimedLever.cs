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
// Date last modified: [18/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TimedLever : MonoBehaviour
{
    [SerializeField] GameObject _timedDoor;

    bool playerCol = false;

    [Tooltip(" the amount of time the door will stay open for when activated by player")]
    [SerializeField] float _doorTime;
    
    float leverTimer;


         
    

    public void ActivateLever()
    {
        leverTimer = Time.time + _doorTime;

        if (leverTimer >= Time.time)
        {
            
            _timedDoor.SetActive(false);
            return;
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

  private void Update()
    {
        if (playerCol && Input.GetKeyDown(KeyCode.L))
        {
            ActivateLever();
        }

        if (leverTimer < Time.time)
        {
            _timedDoor.SetActive(true);
            Debug.Log((int)_doorTime);
        }
    }
}
