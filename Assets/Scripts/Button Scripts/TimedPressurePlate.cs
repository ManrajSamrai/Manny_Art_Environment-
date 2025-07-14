using UnityEngine;
using System.Collections;
using FMODUnity;
public class TimedPressurePlate : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [TimedPressurePlate]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [30/05/25]
    // Description: [the button will open a pathway when triggered and then will closed after a certain amount of time]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _timedDoor;

    StudioEventEmitter _plateSoundEmitter;

    [SerializeField] float _doorTime;
    float _plateTimer;


    void Awake() 
    {
        _plateSoundEmitter = GetComponent<StudioEventEmitter>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayPlateSound();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Activated");
        if (other.gameObject.CompareTag("Player"))
        {

            
            DoorTimer();


        }
    }
    

    void DoorTimer() 
    {

        _plateTimer = Time.time + _doorTime;
        if (_plateTimer >= Time.time)
        {

            _timedDoor.SetActive(false);
            return;
        }




    }




    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
             DoorTimer();


        }



    }
    void Update()
    {
        if (_plateTimer < Time.time)
        {

            _timedDoor.SetActive(true);
        }
    }

    void PlayPlateSound() 
    {
    
        if(_plateSoundEmitter != null) 
        {
            _plateSoundEmitter.Play();
        }
    }


}

