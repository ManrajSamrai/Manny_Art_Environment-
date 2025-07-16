// -----------------------------------------------------------------------------
// File: [ActivationCannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [13/07/25]
// Description: [A cannon that can be loaded and fired manually]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public class ActivationCannon : Cannon
    {
        [SerializeField][Tooltip("Can this cannon be loaded with picked up cannonballs")] bool canBeLoaded;
        public override void Interact(Player_item_Handler player)
        {
            if (!canBeLoaded)
            {
                FindNewCannonBall();
                Fired = FireCannon();
                return;
            }

            SharedInteract(player);
        }
    }
}
