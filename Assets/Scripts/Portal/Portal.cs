// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [03/06/2025]
// Description: [Allows players to use portals to access different parts of the map]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 16/06/2025
// Last modified by: Callum Hadley
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform teleportDestination; // Assign in inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if ( (cc != null))
            {
                cc.enabled = false; // Disable controller to prevent override
                other.transform.position = teleportDestination.position; // Then teleport
                cc.enabled = true; // Re-enable controller
            }
            else
            {
                other.transform.position = teleportDestination.position;
            }
        }
    }
}
