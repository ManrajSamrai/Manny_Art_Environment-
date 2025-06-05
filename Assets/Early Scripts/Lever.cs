// -----------------------------------------------------------------------------
// File: [Lever]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [a general purpose lever]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [03/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] List<GameObject> doors;
    [SerializeField] List<GameObject> invertDoors;
    bool playerCol = false;
    int flipflop = 0;

    public void ActivateLever()
    {
        //TO DO: Add lever animation
        switch (flipflop)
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
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) playerCol = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) playerCol = false;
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
