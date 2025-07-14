// -----------------------------------------------------------------------------
// File: [CannonBall]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/07/25]
// Description: [The way the cannonball interacts with other gameobjects]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public partial class CannonBall : Pickupable_Item_Base
    {
        [SerializeField][Tooltip("How much damage to deal to breakable walls")] int damage;
        [SerializeField][Tooltip("Set flammables on fire")] bool _setAblaze;
        [SerializeField][Tooltip("Whether or not to destroy cannonball on collision")] bool _destroyOnCollision;

        [Header("Custom Properties")]
        [Tooltip("Tick this to use custom properties on this cannon ball\n\nDefault properties are stored on cannon")] public bool UseCustomProperties;
        public float Speed;
        public AnimationCurve EaseOutCurve;
        Collider col;

        [HideInInspector] public bool Launched;

        Collider FindCollider(bool findTrigger)
        {
            Collider[] colliders;
            for (int i = 0; i < (colliders = gameObject.GetComponents<Collider>()).Length; i++)
            {
                if (colliders[i].isTrigger == findTrigger)
                {
                    return colliders[i];
                }
            }
            return null;
        }

        //private void OnCollisionEnter(Collision collision)
        //{
        //    if (Launched && _destroyOnCollision)
        //    {
        //        Destroy(gameObject);
        //    }
        //}

        GameObject obj;

        private void OnTriggerStay(Collider other)
        {
            if (!Launched) return;
            RaycastHit hitInfo;
            col = FindCollider(false);
            Physics.Raycast(transform.position, other.transform.position, out hitInfo, col.bounds.extents.y + 0.05f);

            try
            {
                if ((obj = hitInfo.collider.gameObject).CompareTag("BreakableWall"))
                {
                    obj.GetComponent<BreakableWall>().WallTakeDamage(damage);
                }
            }
            catch { }

            if (obj != null && !obj.CompareTag("Cannon") && _destroyOnCollision)
            {
                Destroy(gameObject);
            }

            try
            {

                if (_setAblaze && obj.GetComponent<Burnable_Obejct>().State == FlammableType.Doused)
                {
                    obj.GetComponent<Burnable_Obejct>().UpdateState(FlammableType.Burning);
                    Debug.Log("Burnt");
                }
            }
            catch { }

        }

        public override void PickUp(Player_item_Handler player)
        {
            col = FindCollider(true);
            col.enabled = false;

            gameObject.layer = 0;
            base.PickUp(player);
        }

        public override void Drop(Player_item_Handler player)
        {
            col.enabled = true;
            base.Drop(player);
        }
    }
}

