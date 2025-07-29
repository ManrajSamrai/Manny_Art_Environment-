using UnityEngine;
using System.Collections;
//using FMODUnity;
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
    // Date last modified: [01/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _timedDoor;

    //StudioEventEmitter plateSoundEmitter;

    [SerializeField] float _doorTime;
    float plateTimer;


    void Awake() 
    {
        //plateSoundEmitter = GetComponent<StudioEventEmitter>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //plateSoundEmitter.Play();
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

        plateTimer = Time.time + _doorTime;
        if (plateTimer >= Time.time)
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
        if (plateTimer < Time.time)
        {

            _timedDoor.SetActive(true);
        }
    }


}

