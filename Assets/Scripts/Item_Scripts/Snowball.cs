// -----------------------------------------------------------------------------
// File: [Snowball]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [16/06/2025]
// Description: [Handles the snowball pickups the player can throw after interacting with a snowpile]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [16/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using System.Collections;
using UnityEngine;

namespace LostRealms.Items {
    public class Snowball : Pickupable_Item_Base {
        [SerializeField] private float _extinguishRadius = 2f;
        [SerializeField] private GameObject _onHitEffect;
        private bool _hitTarget = false;

        public override void PickUp(Player_item_Handler player) => base.PickUp(player);

        public override void Throw(Throw_Path throwPath, Transform target) {
            Debug.LogWarning("Throw called!");
            LockedInPlace = true;
            StartCoroutine(TrackTrajectory(throwPath, target));
        }

        private IEnumerator TrackTrajectory(Throw_Path path, Transform target) {
            while (!_hitTarget) {
                yield return new WaitForFixedUpdate();
                if (Vector3.Distance(transform.position, path.Point3) > 0.1f) {
                    Debug.Log($"Too far from end point! Distance: {Vector3.Distance(transform.position, path.Point3)}");
                    continue;
                }
                Debug.Log("Hit target!");
                _hitTarget = true;
                Collider[] caught = Physics.OverlapSphere(transform.position, _extinguishRadius);
                foreach(Collider coll in caught) {
                    //if (!coll.gameObject.CompareTag("Flammable")) continue;
                    Lit_Flammable_Object flammable = coll.gameObject.GetComponent<Lit_Flammable_Object>();
                    if(flammable == null) {
                        flammable = coll.gameObject.GetComponentInParent<Lit_Flammable_Object>();
                    }
                    if(flammable == null) continue; //If it's still null, then this isn't a lit/unlit object type
                    if (flammable.State != FlammableType.Lit) continue;
                    flammable.UpdateState(FlammableType.Unlit);
                }
            }
            if(_onHitEffect != null) {
                Instantiate(_onHitEffect, transform.position, _onHitEffect.transform.rotation);
            }
            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected() {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, _extinguishRadius);
        }
    }

}