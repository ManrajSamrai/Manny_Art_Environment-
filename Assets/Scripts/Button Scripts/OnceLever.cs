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
// Date last modified: [18/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

public class OnceLever : MonoBehaviour
{
    [Tooltip("the list of doors that will open when triggered")]
    [SerializeField] List<GameObject> _doors;
    //[SerializeField] List<GameObject> invertDoors;    //Needed only for implementation 2. The active state of these doors will be the opposite of the doors in the doors list.
    bool playerCol = false;


    public void ActivateLever()
    {
        //TO DO: Add lever animation

        //Implementation 1: This simply flips the door's active state
        foreach (GameObject door in _doors)
        {
            door.SetActive(false);

        }


    }
    public void OnTriggerStay(Collider other)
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
    }
}
