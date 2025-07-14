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
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level.Cannons
{
    public class CannonInteract : MonoBehaviour
    {
        private InputSystem_Actions _inputActions;
        Rigidbody_Player_Controller _player;

        Player_item_Handler itemHandler;
        static List<Cannon> overlappedCannons = new();
        static List<CannonBall> overlappedCannonBalls = new();

        private void Start()
        {
            itemHandler = gameObject.GetComponent<Player_item_Handler>();
            _player = GetComponent<Rigidbody_Player_Controller>();
            _inputActions = _player.GetActionMap();
            _inputActions.Player.Interact.performed += OnActivate;
        }

        private void OnTriggerStay(Collider other)
        {
            //Cannon cannon = other.gameObject.GetComponent<Cannon>();
            CannonBall cannonBall = other.gameObject.GetComponent<CannonBall>();
            if (other.gameObject.GetComponent(typeof(Cannon)) is Cannon cannon && !overlappedCannons.Contains(cannon))
            {
                overlappedCannons.Add(cannon);
            }

            if (cannonBall != null && !overlappedCannonBalls.Contains(cannonBall))
            {
                overlappedCannonBalls.Add(cannonBall);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            CannonBall cannonBall = other.gameObject.GetComponent<CannonBall>();

            if (other.gameObject.GetComponent(typeof(Cannon)) is Cannon cannon)
            {
                overlappedCannons.Remove(cannon);
            }

            overlappedCannonBalls.Remove(cannonBall);
        }

        bool IterateArray(List<Cannon> cannons = null, List<CannonBall> cannonBalls = null)
        {
            bool cannonsNull;
            for (int i = (cannonsNull = cannons != null) ? cannons.Count - 1 : cannonBalls.Count - 1; i > -1; i--)
            {
                if (cannonsNull)
                {
                    cannons[i].Interact(itemHandler);
                    if (cannons[i].Fired) return true;
                }

                else if (cannonBalls != null && itemHandler.State == Player_item_Handler.InventoryState.EmptyHanded)
                {
                    CannonBall cbScript;
                    if ((cbScript = gameObject.GetComponentInChildren<CannonBall>()) != null)
                    {
                        cbScript.Drop(itemHandler);
                        return true;
                    }

                    else
                    {
                        Debug.Log("No held cannon ball");
                        if (cannonBalls[i].Launched) continue;
                        cannonBalls[i].PickUp(itemHandler);
                        overlappedCannonBalls.RemoveAt(i);
                        return true;
                    }
                }
            }
            return false;
        }
        void OnActivate(InputAction.CallbackContext context)
        {
            if (overlappedCannons.Count != 0)
            {
                if (IterateArray(overlappedCannons)) return;
            }

            if (overlappedCannonBalls.Count != 0)
            {
                IterateArray(null, overlappedCannonBalls);
            }
        }
    }
}

