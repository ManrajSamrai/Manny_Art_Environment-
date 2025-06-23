// -----------------------------------------------------------------------------
// File: [Horn_PickUps]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [16/06/25]
// Description: [picks and drops horn and can use too]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [16/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using LostRealms.Level;
using LostRealms.Player;

namespace LostRealms.Items
{
    public class Horn_Pickup : Pickupable_Item_Base
    {
        private void Awake()
        {
            _originalParent = transform.parent;
        }

        public override void PickUp(Player_item_Handler player)
        {
            transform.parent = player.transform;
            transform.localPosition = Vector3.right * 1;
        }

        public override void Drop(Player_item_Handler player)
        {
            base.Drop(player);
        }

        public override void Use(Player_item_Handler player)
        {
            base.Use(player);

            //enemy scare logic
        }
    }
}