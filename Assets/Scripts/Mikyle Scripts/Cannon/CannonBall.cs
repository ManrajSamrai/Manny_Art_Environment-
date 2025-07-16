// -----------------------------------------------------------------------------
// File: [CannonBall]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/06/25]
// Description: [Deal damage to breakable wall]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [11/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public partial class CannonBall : Pickupable_Item_Base
    {
        [SerializeField][Tooltip("How much damage to deal to breakable walls")] int damage;
        [SerializeField] bool _setAblaze;

        [Header("Custom Properties")]
        [Tooltip("Tick this to use custom properties on this cannon ball\n\nDefault properties are stored on cannon")] public bool UseCustomProperties;
        public float Speed;
        public AnimationCurve EaseOutCurve;

        [HideInInspector] public bool Launched;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("BreakableWall") && Launched)
            {
                collision.gameObject.GetComponent<BreakableWall>().WallTakeDamage(damage);
            }

            try
            {
                if (collision.gameObject.CompareTag("Flammable") && _setAblaze && collision.gameObject.GetComponent<Burnable_Obejct>().State == FlammableType.Doused)
                {
                    collision.gameObject.GetComponent<Burnable_Obejct>().UpdateState(FlammableType.Burning);
                    Debug.Log("Burnt");
                }
            }
            catch { }

            Launched = false;
        }

        public override void PickUp(Player_item_Handler player)
        {
            base.PickUp(player);
        }

        public override void Drop(Player_item_Handler player)
        {
            base.Drop(player);
        }

        public override void Throw(Throw_Path throwPath, Transform target)
        {
            transform.parent = null;
            base.Throw(throwPath, target);
        }
    }
}

