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
        [SerializeField][Tooltip("How much damage to deal to breakable walls")] int damageToWalls;
        [SerializeField][Tooltip("Set flammables on fire")] bool _setAblaze;
        [SerializeField] bool damagePlayer;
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
            for (int i = 0; i < (colliders = GetComponents<Collider>()).Length; i++)
            {
                if (colliders[i].isTrigger == findTrigger)
                {
                    return colliders[i];
                }
            }
            return null;
        }

        public void RemoveOutline()
        {
            if (transform.childCount > 0)
            {
                transform.GetChild(0).transform.parent = null;
            }
        }

        //private void OnCollisionEnter(Collision collision)
        //{
        //    if (Launched && _destroyOnCollision)
        //    {
        //        Destroy(gameObject);
        //    }
        //}

        GameObject obj;
        bool dealtDamage = false;
        private void OnTriggerStay(Collider other)
        {
            if (!Launched) return;
            RaycastHit hitInfo;
            col = FindCollider(false);
            Vector3 direction = (other.transform.position - transform.position).normalized;

            Physics.Raycast(transform.position, direction, out hitInfo, col.bounds.extents.y + 0.05f);

            if (hitInfo.collider != null && (obj = hitInfo.collider.gameObject).CompareTag("BreakableWall") && !dealtDamage)
            {
                obj.GetComponent<BreakableWall>().WallTakeDamage(damageToWalls);
                dealtDamage = true;
            }

            if (obj != null)
            {
                if (obj.TryGetComponent<Burnable_Obejct>(out Burnable_Obejct burnable_Obejct) == true && _setAblaze && burnable_Obejct.State == FlammableType.Doused)
                {
                    burnable_Obejct.UpdateState(FlammableType.Burning);
                    Debug.Log("Burnt");
                }

                else if (obj.TryGetComponent<Player_Health>(out Player_Health playerHealth) == true && damagePlayer)
                {
                    playerHealth.PlayerTakeDamage();
                }

                if (_destroyOnCollision)
                {
                    Destroy(gameObject);
                }
            }

        }

        private void OnTriggerExit(Collider other)
        {
            if (obj != null && obj.CompareTag("BreakableWall"))
            {
                Debug.Log("Done");
                dealtDamage = false;
            }
        }

        public override void PickUp(Player_item_Handler player)
        {
            col = FindCollider(true);
            col.enabled = false;

            base.PickUp(player);
        }

        public override void Drop(Player_item_Handler player)
        {
            col.enabled = true;
            base.Drop(player);
        }
    }
}

