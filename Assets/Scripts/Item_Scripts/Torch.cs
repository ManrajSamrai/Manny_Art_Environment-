// -----------------------------------------------------------------------------
// File: [Torch]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [17/07/2025]
// Description: [Torch item's class for handling throwing the torch and lighting up braziers/flammable objects.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [06/08/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace LostRealms.Items {
    public class Torch : Pickupable_Item_Base {
        [SerializeField, Tooltip("How big of a radius to check for flammable objects to light when thrown at a target.")] private float _flammableRadius = 1f;
        [SerializeField] private GameObject _onHitEffect;
        private bool _hitTarget = false;
        private Lit_Flammable_Object _litObject;

        private void Awake() {
            _litObject = GetComponent<Lit_Flammable_Object>();
        }

        public override void PickUp(Player_item_Handler player) {
            LockedInPlace = false;
            transform.parent = player.transform;
            player.PickedUpTorch(_litObject);
        }

        public override void Throw(Throw_Path throwPath, Transform target) {
            LockedInPlace = true;
            StartCoroutine(TrackTrajectory(throwPath, target));
        }


        protected override IEnumerator TrackTrajectory(Throw_Path path, Transform target) {
            while (!_hitTarget) {
                yield return new WaitForFixedUpdate();
                if (Vector3.Distance(transform.position, target.position) > 0.1f) {
                    continue;
                }
                _hitTarget = true;
                if (_litObject.State == FlammableType.Lit) {
                    Collider[] caught = Physics.OverlapSphere(transform.position, _flammableRadius);
                    foreach (Collider coll in caught) {
                        //if (!coll.gameObject.CompareTag("Flammable")) continue;
                        Lit_Flammable_Object flammable = coll.gameObject.GetComponent<Lit_Flammable_Object>();
                        if (flammable == null) {
                            flammable = coll.gameObject.GetComponentInParent<Lit_Flammable_Object>();
                        }
                        if (flammable == null) continue; //If it's still null, then this isn't a lit/unlit object type
                        if (flammable.State != FlammableType.Unlit) continue;
                        flammable.UpdateState(FlammableType.Lit);
                    }
                }
                ITargetTriggerable trigger = target.GetComponent<ITargetTriggerable>();
                if (trigger != null) trigger.Trigger(this);
            }
            if (_onHitEffect != null && _litObject.State == FlammableType.Lit) {
                Instantiate(_onHitEffect, transform.position, _onHitEffect.transform.rotation);
            }
            Destroy(gameObject);
        }
    }
}