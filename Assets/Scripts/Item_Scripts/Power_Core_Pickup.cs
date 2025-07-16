// -----------------------------------------------------------------------------
// File: [Power_Core_Pickup]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [11/06/2025]
// Description: [Class for the power core items.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [12/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Items {
    public class Power_Core_Pickup : Pickupable_Item_Base {
        public Core_Charge ChargeState = Core_Charge.Uncharged; //True if charged, false if not charged
        [field: SerializeField] public Core_Colour Colour { get; private set; } = Core_Colour.Red;

        private void Awake() {
            _originalParent = transform.parent;
        }

        public override void PickUp(Player_item_Handler player) {
            transform.parent = player.transform;
            transform.localPosition = Vector3.up * 2;
        }

        public override void Drop(Player_item_Handler player) {
            base.Drop(player);
        }



    }
}