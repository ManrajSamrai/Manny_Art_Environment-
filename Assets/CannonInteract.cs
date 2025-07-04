// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/06/25]
// Description: [Allows the player to interact with the cannon]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [03/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class CannonInteract : MonoBehaviour
{
    Cannon cannonScript;
    bool overlap;
    private void OnTriggerEnter(Collider other)
    {
        overlap = (cannonScript = other.gameObject.GetComponent<Cannon>()) != null;
    }

    private void OnTriggerExit(Collider other)
    {
        overlap = (cannonScript = other.gameObject.GetComponent<Cannon>()) != null ? false : overlap;
    }

    void OnActivate()
    {
        if (overlap)
        {
            cannonScript.FireCannon();
        }
    }
}
