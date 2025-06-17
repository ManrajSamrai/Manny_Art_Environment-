// -----------------------------------------------------------------------------
// File: [Player_Item_Handler]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [11/06/2025]
// Description: [Class in charge of handling items the player has picked up and the general item pick up mechanics (throwing, dropping, picking up, etc)]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [17/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Util;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Player {
    internal struct PreviousEntry {
        public Renderer Renderer;
        public Material PreviousMaterial;
    }
    
    public class Player_item_Handler : MonoBehaviour {
        [field: SerializeField] public InventoryState State { get; private set; } = InventoryState.EmptyHanded;
        public Rigidbody_Player_Controller Player => _player;
        public Pickupable_Item_Base HeldItem => _heldItem;
        public Lit_Flammable_Object HeldTorch => _heldTorch;
        [SerializeField] private Lit_Flammable_Object _heldTorch;
        [SerializeField, Range(0, 10f)] private float _interactionRadius = 5f;
        [SerializeField, Range(0, 25f)] private float _throwDetectionRadius = 15f;
        [SerializeField] private Rigidbody_Player_Controller _player;
        [SerializeField] private Material _highlightMaterial;
        private Pickupable_Item_Base _heldItem;
        private InputSystem_Actions _inputActions;
        private Transform _nearestTarget;
        private Pickupable_Item_Base _nearestItem;
        private IInteractable _nearestInteractable;
        private PreviousEntry _previousTarget;
        private PreviousEntry _previousItem;
        private PreviousEntry _previousInteractable;

        private void Start() {
            if(_player == null) _player = GetComponent<Rigidbody_Player_Controller>();
            _inputActions = _player.GetActionMap();
            _inputActions.Player.Interact.performed += OnInteract; //Removed the interactions from inputsystem_actions to fix .performed never firing on interact.
            _inputActions.Player.Attack.performed += OnAttack;
            _inputActions.Player.Drop.performed += OnDrop;
            _inputActions.Player.Activate.performed += OnUse;

            StartCoroutine(DoTickCheck());
        }

        private void OnAttack(InputAction.CallbackContext context) => ThrowItem();

        

        private void OnUse(InputAction.CallbackContext context) => UseItem();

        private void OnDrop(InputAction.CallbackContext context) => DropItem();

        private void OnInteract(InputAction.CallbackContext context) {
            //Collider[] caught = Physics.OverlapSphere(transform.position, 10f, LayerMask.GetMask("Interactable"));
            //if (caught.Length <= 0) return;
            //float prevDist = float.MaxValue;
            //IInteractable interactable = null;
            //Pickupable_Item_Base item = null;

            //foreach (Collider coll in caught) {
            //    if (coll.transform.IsChildOf(_player.transform)) continue;
            //    if (Vector3.Dot(transform.forward, (coll.transform.position - transform.position).normalized) < 0.3f) continue;
            //    float dist = Vector3.Distance(transform.position, new Vector3(coll.transform.position.x, transform.position.y, coll.transform.position.z));//coll.transform.position);
            //    if (dist > prevDist) continue;
            //    if (coll.gameObject.CompareTag("Pickupable")) {
            //        Pickupable_Item_Base tmp = coll.gameObject.GetComponent<Pickupable_Item_Base>();
            //        if (tmp.LockedInPlace) {
            //            Debug.Log($"Item is locked! Item: {coll.gameObject.name}");
            //            continue;
            //        }
            //        prevDist = dist;
            //        item = tmp;
            //        continue;
            //    }
            //    prevDist = dist;
            //    IInteractable inter = coll.gameObject.GetComponent<IInteractable>();
            //    if(inter != null) interactable = inter;
            //}
            if(_nearestItem != null && _heldItem == null) {
                PickupItem(_nearestItem);
                return;
            }
            if(_nearestInteractable != null) {
                _nearestInteractable.Interact(this);
            }
        }

        private IEnumerator DoTickCheck() {
            while (gameObject.activeSelf) {
                HighlightInteractable();
                HighlightTarget();
                CleanupHighlighted();
                yield return new WaitForSeconds(0.1f);
            }
        }

        private void CleanupHighlighted() {
            if(_previousInteractable.Renderer != null && Vector3.Distance(transform.position, _previousInteractable.Renderer.transform.position) > _interactionRadius) { //Check if too far away
                _previousInteractable.Renderer.material = _previousInteractable.PreviousMaterial;
                _nearestInteractable = null;
            }
            if (_previousItem.Renderer != null && (Vector3.Distance(transform.position, _previousItem.Renderer.transform.position) > _interactionRadius || _heldItem != null) ) {
                _previousItem.Renderer.material = _previousItem.PreviousMaterial;
                _nearestItem = null;
            }
            //Check if they're within the vision cone & looking at the target
            if (_previousTarget.Renderer != null && (Vector3.Distance(transform.position, _previousTarget.Renderer.transform.position) > _throwDetectionRadius || Vector3.Dot(transform.forward, _previousTarget.Renderer.transform.position - transform.position) < 0.5f)) {
                _previousTarget.Renderer.material = _previousTarget.PreviousMaterial;
                _nearestTarget = null;
            }
        }

        private void HighlightInteractable() {
            Collider[] caught = Physics.OverlapSphere(transform.position, 10f, LayerMask.GetMask("Interactable"));
            if (caught.Length <= 0) return;
            float prevDist = float.MaxValue;
            IInteractable interactable = null;
            Transform intObj = null;
            Pickupable_Item_Base item = null;

            foreach (Collider coll in caught) {
                if (coll.transform.IsChildOf(_player.transform)) continue;
                if (Vector3.Dot(transform.forward, (coll.transform.position - transform.position).normalized) < 0.3f) continue;
                float dist = Vector3.Distance(transform.position, new Vector3(coll.transform.position.x, transform.position.y, coll.transform.position.z));//coll.transform.position);
                if (dist > prevDist) continue;
                if (coll.gameObject.CompareTag("Pickupable")) {
                    Pickupable_Item_Base tmp = coll.gameObject.GetComponent<Pickupable_Item_Base>();
                    if (tmp.LockedInPlace) {
                        continue;
                    }
                    prevDist = dist;
                    item = tmp;
                    continue;
                }
                prevDist = dist;
                IInteractable inter = coll.gameObject.GetComponent<IInteractable>();
                if (inter != null) {
                    interactable = inter;
                    intObj = coll.transform;
                }
            }
            Renderer renderer = null;
            if(item != null && _heldItem == null) {
                _nearestItem = item;
                renderer = item.GetComponent<Renderer>();
                if(_previousItem.Renderer != null) {
                    _previousItem.Renderer.material = _previousItem.PreviousMaterial;
                }
                _previousItem = new PreviousEntry() {Renderer = renderer, PreviousMaterial = renderer.material};
                renderer.material = _highlightMaterial;
            }
            if (interactable != null) {
                _nearestInteractable = interactable;
                renderer = intObj.GetComponent<Renderer>();
                if (_previousInteractable.Renderer != null) {
                    _previousInteractable.Renderer.material = _previousInteractable.PreviousMaterial;
                }
                _previousInteractable = new PreviousEntry() { Renderer = renderer, PreviousMaterial = renderer.material };
                renderer.material = _highlightMaterial;
            }
        }

        private void HighlightTarget() {
            if (_heldItem == null || !_heldItem.Throwable) return;
            Collider[] caught = Physics.OverlapSphere(transform.position, _throwDetectionRadius);
            float prevDist = float.MaxValue;
            Transform target = null;
            foreach(Collider coll in caught) {
                if (!coll.gameObject.CompareTag("Targetable")) continue;
                if (Vector3.Dot(transform.forward, (coll.transform.position - transform.position)) < 0.5f) continue;
                float dist = Vector3.Distance(transform.position, coll.transform.position);
                if (dist > prevDist) continue;
                prevDist = dist;
                target = coll.transform;
            }
            if (target == null) return;
            _nearestTarget = target;
            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer != null) {
                _previousTarget = new PreviousEntry() { Renderer = renderer, PreviousMaterial = renderer.material };
                renderer.material = _highlightMaterial;
            }
        }

        public void PickupItem(Pickupable_Item_Base item) {
            if (_heldItem != null) return;
            State = InventoryState.HasItem;
            _heldItem = item;
            _player.MovementSpeed = _player.MovementSpeed * item.SpeedMultiplier;
            item.PickUp(this);
        }

        //Find target within radius
        //Check if player is facing the target
        //Calculate path from player to target for the item to follow
        //Fire a Throw() method on the item, for items that have unique logic when thrown
        private void ThrowItem() {
            if (_heldItem == null || !HeldItem.Throwable) return;
            if (_nearestTarget == null) return;
            //Collider[] caught = Physics.OverlapSphere(transform.position, _throwDetectionRadius);
            //Transform target = null;
            //float prevDist = float.MaxValue;
            //foreach (Collider coll in caught) {
            //    if (!coll.gameObject.CompareTag("Targetable")) continue;
            //    if (Vector3.Dot(transform.forward, (coll.transform.position - transform.position)) < 0.5f) continue;
            //    float dist = Vector3.Distance(transform.position, coll.transform.position);
            //    if (dist > prevDist) continue;
            //    prevDist = dist;
            //    target = coll.transform;
            //}
            //if (target == null) return;
            Throw_Path path = new Throw_Path() { Point0 = _heldItem.transform.position, Point1 = _heldItem.transform.position + (Vector3.up * 5f), Point2 = _nearestTarget.position + (Vector3.up * 1.5f), Point3 = _nearestTarget.position };
            StartCoroutine(DoThrow(path));
            _heldItem.LockedInPlace = true;
            _heldItem.Throw(path, _nearestTarget);
            DropItem();
        }

        public void UseItem() {
            if (_heldItem == null) return;
            _heldItem.Use(this);
        }
        public void DropItem() {
            if (HeldItem == null) return;
            State = InventoryState.EmptyHanded;
            _heldItem.transform.parent = _heldItem.OriginalParent;
            _heldItem.transform.position = _player.transform.position + (_player.transform.forward * 2);
            _player.MovementSpeed = _player.BaseSpeed;
            _heldItem.Drop(this);
            _heldItem = null;
        }

        private IEnumerator DoThrow(Throw_Path path) {
            Transform item = _heldItem.transform;
            Pickupable_Item_Base itemBase = _heldItem;
            float currentTime = 0;
            while (currentTime < 1f && item != null) {
                currentTime += Time.deltaTime;
                item.position = Maths_Helpers.GetPointOnBezier(path.Point0, path.Point1, path.Point2, path.Point3, currentTime);
                yield return new WaitForEndOfFrame();
            }
            itemBase.LockedInPlace = false;
        }

        private void OnDrawGizmosSelected() {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactionRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _throwDetectionRadius);
        }


        public enum InventoryState {
            EmptyHanded,
            HasItem
        }
    }
}