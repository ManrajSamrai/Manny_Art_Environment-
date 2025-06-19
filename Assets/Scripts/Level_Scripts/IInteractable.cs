// -----------------------------------------------------------------------------
// File: [IInteractable]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [11/06/2025]
// Description: [Interface that any object which requires the player to interact with should implement.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [12/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using LostRealms.Player;

namespace LostRealms.Level {
    public interface IInteractable {
        /// <summary>
        /// Interaction requiring information about the player's current held item status.
        /// </summary>
        /// <param name="player"></param>
        public void Interact(Player_item_Handler player);
    }
}
