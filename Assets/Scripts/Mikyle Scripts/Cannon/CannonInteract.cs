// -----------------------------------------------------------------------------
// File: [CannonInteract]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/06/25]
// Description: [Allows the player to interact with the cannon]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [17/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level.Cannons
{
    public class CannonInteract : CoreInputs
    {
        Player_item_Handler itemHandler;
        static List<Cannon> overlappedCannons = new();

        private void Start()
        {
            itemHandler = gameObject.GetComponent<Player_item_Handler>();
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.GetComponent(typeof(Cannon)) is Cannon cannon && !overlappedCannons.Contains(cannon))
            {
                overlappedCannons.Add(cannon);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.GetComponent(typeof(Cannon)) is Cannon cannon)
            {
                overlappedCannons.Remove(cannon);
            }
        }

        bool IterateArray(List<Cannon> cannons)
        {
            for (int i = cannons.Count - 1; i > -1; i--)
            {
                cannons[i].Interact(itemHandler);
                if (cannons[i].Fired) return true;
            }
            return false;
        }
        protected override void OnInteract(InputAction.CallbackContext context)
        {
            if (overlappedCannons.Count != 0)
            {
                if (IterateArray(overlappedCannons)) return;
            }

            //if (overlappedCannonBalls.Count != 0)
            //{
            //    IterateArray(null, overlappedCannonBalls);
            //}
        }
    }
}

