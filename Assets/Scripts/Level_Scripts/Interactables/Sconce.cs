// -----------------------------------------------------------------------------
// File: [Sconce]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [18/07/2025]
// Description: [Class that handles giving the player a torch when they don't have one.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level {
    public class Sconce : MonoBehaviour, IInteractable {
        [SerializeField] private Lit_Flammable_Object _sconceTorch;
        [SerializeField] private FlammableType _litState = FlammableType.Lit;
        private bool _hasTorch = true;

        private void Awake() {
            _sconceTorch.UpdateState(_litState);
        }

        public void Interact(Player_item_Handler player) {
            if (!_hasTorch) return;
            _hasTorch = false;
            player.PickedUpTorch(_sconceTorch);
        }
    }
}