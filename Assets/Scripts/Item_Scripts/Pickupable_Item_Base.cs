// -----------------------------------------------------------------------------
// File: [Pickupable_Item_Base]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [11/06/2025]
// Description: [Base class for any item that can be picked up.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using System.Collections;
using UnityEngine;

namespace LostRealms.Items {
    public struct Throw_Path {
        public Vector3 Point0, Point1, Point2, Point3;
    }
    public enum WeightGroup {
        Light,
        Medium,
        Heavy
    }
    public abstract class Pickupable_Item_Base : MonoBehaviour {
        [field: SerializeField, HideInInspector] public WeightGroup ItemWeight { get; private set; } = WeightGroup.Light;
        [field: SerializeField, HideInInspector] public bool Throwable { get; protected set; } = false;
        [SerializeField] public bool UsesOwnThrowLogic { get; protected set; } = false;
        [HideInInspector] public bool LockedInPlace = false;
        public Transform OriginalParent => _originalParent;
        protected Transform _originalParent = null;
        public float SpeedMultiplier { get {
                float ret = 0;
                switch (ItemWeight) {
                    case WeightGroup.Light:
                        ret = 1f;
                        break;
                    case WeightGroup.Medium:
                        ret = 0.8f;
                        break;
                    case WeightGroup.Heavy:
                        ret = 0.6f;
                        break;
                }
                return ret;
            } set { } }

        public virtual void PickUp(Player_item_Handler player) {
            transform.parent = player.transform;
            transform.localPosition = Vector3.up * 2;
        }

        public virtual void Drop(Player_item_Handler player) { }

        public virtual void Use(Player_item_Handler player) { }
        /// <summary>
        /// Provides the calculated curved path to the target. Feed the points into GetPointOnBezier in Maths_Helpers to get current point.
        /// </summary>
        /// <param name="throwPath"></param>
        public virtual void Throw(Throw_Path throwPath, Transform target) {
            LockedInPlace = true;
            StartCoroutine(TrackTrajectory(throwPath, target));
        }

        protected virtual IEnumerator TrackTrajectory(Throw_Path path, Transform target) {
            bool isHit = false;
            while (!isHit) {
                yield return new WaitForFixedUpdate();
                if (Vector3.Distance(transform.position, target.position) > 0.1f) {
                    continue;
                }
                isHit = true;
                ITargetTriggerable trigger = target.GetComponent<ITargetTriggerable>();
                trigger?.Trigger(this);
            }
        }
    }
}