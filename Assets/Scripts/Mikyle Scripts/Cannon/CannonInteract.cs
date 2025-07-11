// -----------------------------------------------------------------------------
// File: [CannonInteract]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/07/25]
// Description: [Allows the player to interact with the latest cannon that they overlapped with]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [11/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Player;
using System.Collections.Generic;
using UnityEngine;

public class CannonInteract : MonoBehaviour
{
    Player_item_Handler itemHandler;
    static List<Cannon> overlappedCannons = new();
    static List<CannonBall> overlappedCannonBalls = new();

    private void OnTriggerStay(Collider other)
    {
        Cannon cannon = other.gameObject.GetComponent<Cannon>();
        CannonBall cannonBall = other.gameObject.GetComponent<CannonBall>();
        if (cannon != null && overlappedCannons.Contains(cannon) == false)
        {
            overlappedCannons.Add(cannon);
        }

        if (cannonBall != null && overlappedCannonBalls.Contains(cannonBall) == false)
        {
            overlappedCannonBalls.Add(cannonBall);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Cannon cannon = other.gameObject.GetComponent<Cannon>();
        CannonBall cannonBall = other.gameObject.GetComponent<CannonBall>();

        overlappedCannons.Remove(cannon);
        overlappedCannonBalls.Remove(cannonBall);
    }

    bool IterateArray(List<Cannon> cannons = null, List<CannonBall> cannonBalls = null)
    {
        for (int i = cannons != null ? cannons.Count - 1 : cannonBalls.Count - 1; i > -1; i--)
        {
            if (cannons != null)
            {
                cannons[i].Interact(itemHandler);
                if (cannons[i].Fired) return true;
            }

            else if (cannonBalls != null)
            {
                if (gameObject.GetComponentInChildren<CannonBall>() != null)
                {
                    gameObject.GetComponentInChildren<CannonBall>().Drop(itemHandler);
                    return true;
                }

                else
                {
                    Debug.Log("No held cannon ball");
                    cannonBalls[i].PickUp(itemHandler);
                    overlappedCannonBalls.RemoveAt(i);
                    return true;
                }
            }
        }
        return false;
    }
    void OnActivate()
    {
        if (itemHandler == null) itemHandler = gameObject.GetComponent<Player_item_Handler>();
        
        if (overlappedCannons.Count != 0)
        {
            Debug.Log(overlappedCannons);
            if (IterateArray(overlappedCannons)) return;
        }

        if (overlappedCannonBalls.Count != 0)
        {
            IterateArray(null, overlappedCannonBalls);
        }
    }
}
