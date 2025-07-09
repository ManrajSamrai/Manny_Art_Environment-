// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/07/25]
// Description: [Allows the player to interact with the latest cannon that they overlapped with]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using UnityEngine;

public class CannonInteract : MonoBehaviour
{
    Cannon cannonScript;
    List<Cannon> overlappedCannons = new();

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Cannon>() != null)
        {
            overlappedCannons.Add(other.gameObject.GetComponent<Cannon>());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<Cannon>() != null)
        {
            overlappedCannons.Remove(other.gameObject.GetComponent<Cannon>());
        }
    }

    void OnActivate()
    {
        if (overlappedCannons.Count != 0)
        {
            for (int i = overlappedCannons.Count - 1; i > -1; i--)
            {
                if (overlappedCannons[i].FireCannon(true) == true) return;
            }
        }
    }
}
