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
// Date last modified: [02/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.InputSystem;

public class Lever : MonoBehaviour
{
    [SerializeField] GameObject door;
    bool playerCol = false;
    int flipflop = 0;

    void ActivateLever()
    {
        //TO DO: Add lever animation
        switch (flipflop)
        {
            case 0:
                door.SetActive(false);
                flipflop = 1;
                break;
            case 1:
                door.SetActive(true);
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

    public void OnActivate()
    {
        if (playerCol)
        {
            ActivateLever();
        }
    }

/*    private void Update()
    {
        if (playerCol && Input.GetKeyDown(KeyCode.L))
        {
            ActivateLever();
        }
    }*/
}
