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
// Date last modified: [01/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using System.Collections.Generic;
using UnityEngine;

public class OnceLever : MonoBehaviour
{
    [SerializeField] List<GameObject> doors;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool playerCol = false;
    StudioEventEmitter onceLeverEmitter;

    void Awake() 
    {
        onceLeverEmitter = gameObject.GetComponent<StudioEventEmitter>();
    }
    public void ActivateLever()
    {
        //TO DO: Add lever animation

        //Implementation 1: This simply flips the door's active state
        foreach (GameObject door in doors)
        {
            Destroy(door);
            onceLeverEmitter.Play();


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
        if (playerCol == true && Input.GetKeyDown(KeyCode.L))
        {
            ActivateLever();
        }
    }
}
