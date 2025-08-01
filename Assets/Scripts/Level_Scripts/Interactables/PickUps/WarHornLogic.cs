// -----------------------------------------------------------------------------
// File: WarHornLogic
// Author: ???
// Contributors: Veronica, Joshua Byrne, Scott Tinsley
//
//
// Created: ???
//
// Description: This is our warhorn script that makes enemies run away when triggured this ensures that if the player is j
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  02/06/2025
//  16/06/2025
//  24/06/2025
//  01/08/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using UnityEngine;
using LostRealms.Level;
using LostRealms.Player;

namespace LostRealms.Items
{
    public class WarHornLogic : Pickupable_Item_Base
    {

        public float searchRadius = 15f;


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

            Collider[] hits = Physics.OverlapSphere(transform.position, searchRadius);

            foreach (Collider hit in hits)
            {
                if (hit.gameObject == this.gameObject || hit.CompareTag("Player"))
                    continue;

                RollingEnemy enemy0 = hit.GetComponent<RollingEnemy>();
                FlyingShootingEnemy enemy1 = hit.GetComponent<FlyingShootingEnemy>();
                Levitation enemy2 = hit.GetComponent<Levitation>();
                RunningShootingEnemy enemy3 = hit.GetComponent<RunningShootingEnemy>();
                RevampedGroundEnemy enemy4 = hit.GetComponent<RevampedGroundEnemy>();

                if (enemy0 != null)
                {
                    enemy0.overrideToPatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }

                if (enemy1 != null)
                {
                    enemy1.overrideToPatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }

                if (enemy2 != null)
                {
                    enemy2.overrideToPatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }

                if (enemy3 != null)
                {
                    enemy3.overrideToPatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }
                if (enemy4 != null)
                {
                    enemy4.overridePatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }

    }
}