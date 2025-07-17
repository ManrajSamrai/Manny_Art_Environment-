// -----------------------------------------------------------------------------
// File: [TimedLever]
// Author: [Alex Costin]
// Contributors: [Alex Costin, Mikyle Y]
// Created: [09/06/25]
// Description: [a  lever that actvates a timer]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [17/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;


public class TimedLever : CoreInputs
{
    [SerializeField] GameObject _timedDoor;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool playerCol = false;

    [SerializeField] float _doorTime;
    float leverTimer;
    StudioEventEmitter leverSoundEmitter;

    private void Awake()
    {
        leverSoundEmitter = GetComponent<StudioEventEmitter>();
    }


    public void ActivateLever()
    {
        leverSoundEmitter.Play();
        //TO DO: Add lever animation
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

        if (leverTimer < Time.time)
        {
            _timedDoor.SetActive(true);
            Debug.Log((int)_doorTime);
        }
    }

    protected override void OnInteract(InputAction.CallbackContext context)
    {
        if (playerCol)
        {
            ActivateLever();
        }
    }
}
