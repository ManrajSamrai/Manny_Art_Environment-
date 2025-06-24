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
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }

    }
}