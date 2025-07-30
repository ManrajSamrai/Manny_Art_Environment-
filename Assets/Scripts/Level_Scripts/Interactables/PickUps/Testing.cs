using UnityEngine;
using LostRealms.Level;
using LostRealms.Player;

namespace LostRealms.Items
{
    public class Testing : Pickupable_Item_Base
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