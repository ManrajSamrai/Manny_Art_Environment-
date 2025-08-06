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
// Date last modified: [18/07/2025]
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
        public GameObject OutlineObject;
    }
    
    public class Player_item_Handler : MonoBehaviour {
        [field: SerializeField] public InventoryState State { get; private set; } = InventoryState.EmptyHanded;
        public Rigidbody_Player_Controller Player => _player;
        public Pickupable_Item_Base HeldItem => _heldItem;
        public Lit_Flammable_Object HeldTorch => _heldTorch;
        [SerializeField] private Transform _heldTorchPosition;
        [SerializeField, Range(0, 2f)] private float _interactionRadius = 3f;
        [SerializeField, Range(0, 8f)] private float _throwDetectionRadius = 8f;
        [SerializeField] private Rigidbody_Player_Controller _player;
        [SerializeField] private Material _highlightMaterial;
        private Lit_Flammable_Object _heldTorch;
        private Pickupable_Item_Base _heldItem;
        private InputSystem_Actions _inputActions;
        private Transform _nearestTarget;
        private Pickupable_Item_Base _nearestItem;
        private IInteractable _nearestInteractable;
        private PreviousEntry _previousTarget;
        private PreviousEntry _previousItem;
        private PreviousEntry _previousInteractable;
        //Outline highlight stuff
        private GameObject _itemHighlight;
        private GameObject _interactableHighlight;
        private GameObject _targetableHighlight;
        private MeshFilter _itemHFilter;
        private MeshFilter _interactableHFilter;
        private MeshFilter _targetableHFilter;
        private Transform _nearestInteractableTransform;

        private void Start() {
            if(_player == null) _player = GetComponent<Rigidbody_Player_Controller>();
            _inputActions = _player.GetActionMap();
            _inputActions.Player.Interact.performed += OnInteract; //Removed the interactions from inputsystem_actions to fix .performed never firing on interact.
            _inputActions.Player.Attack.performed += OnAttack;
            _inputActions.Player.Drop.performed += OnDrop;
            _inputActions.Player.Activate.performed += OnUse;

            _itemHighlight = new GameObject();
            _interactableHighlight = new GameObject();
            _targetableHighlight = new GameObject();
            SetupHightlight(_itemHighlight, ref _itemHFilter);
            SetupHightlight(_interactableHighlight, ref _interactableHFilter);
            SetupHightlight(_targetableHighlight, ref _targetableHFilter);

            StartCoroutine(DoTickCheck());
        }
        
        private void SetupHightlight(GameObject obj, ref MeshFilter filter) {
            Debug.Log(obj, filter);
            Renderer rend = obj.AddComponent<MeshRenderer>();
            filter = obj.AddComponent<MeshFilter>();
            rend.material = _highlightMaterial;
            obj.SetActive(false);
            obj.name = "Outline";
        }

        private void OnAttack(InputAction.CallbackContext context) => ThrowItem();

        

        private void OnUse(InputAction.CallbackContext context) => UseItem();

        private void OnDrop(InputAction.CallbackContext context) => DropItem();

        private void OnInteract(InputAction.CallbackContext context) {
            if (_nearestInteractable != null && _nearestItem != null) {
                float interactableDist = Vector3.Distance(transform.position, _previousInteractable.Renderer.transform.position);
                float itemDist = Vector3.Distance(transform.position, _previousItem.Renderer.transform.position);
                if (interactableDist < itemDist) {
                    _nearestInteractable.Interact(this);
                } else if(_heldItem == null) {
                    PickupItem(_nearestItem);
                }
                return;
            }
            if(_nearestInteractable != null) {
                _nearestInteractable.Interact(this);
                return;
            }
            if(_nearestItem != null && _heldItem == null) {
                PickupItem(_nearestItem);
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

        private bool AllowInteractableHighlight(PreviousEntry toCheck, float maxRadius) {
            if (toCheck.Renderer == null) return false;
            if (Vector3.Distance(transform.position, toCheck.Renderer.transform.position) > maxRadius) {
                return false;
            }
            if (Vector3.Dot(transform.forward, toCheck.Renderer.transform.position - transform.position) < 0.2f) {
                return false;
            }
            if(Physics.Raycast(transform.position, toCheck.Renderer.transform.position - transform.position, out RaycastHit hit, maxRadius)) {
                if (hit.collider.isTrigger) return true;
                return (hit.transform == toCheck.Renderer.transform || hit.transform.IsChildOf(toCheck.Renderer.transform));
            }

            return true;
        }

        private void CleanupHighlighted() {
            if (_previousInteractable.Renderer != null && !AllowInteractableHighlight(_previousInteractable, _interactionRadius)) {
                _previousInteractable.Renderer.material = _previousInteractable.PreviousMaterial;
                _nearestInteractable = null;
                _nearestInteractableTransform = null;
                _interactableHighlight.SetActive(false);
            }
            if (_previousItem.Renderer != null && !AllowInteractableHighlight(_previousItem, _interactionRadius)) {
                _previousItem.Renderer.material = _previousItem.PreviousMaterial;
                _itemHighlight.SetActive(false);
                _nearestItem = null;
            }
            if (_previousTarget.Renderer != null && !AllowInteractableHighlight(_previousTarget, _throwDetectionRadius)) {
                _previousTarget.Renderer.material = _previousTarget.PreviousMaterial;
                _nearestTarget = null;
                _targetableHighlight.SetActive(false);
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
            if(item != null && _heldItem == null && _nearestItem != item) {
                _nearestItem = item;
                if(_previousItem.Renderer != null) {
                    _previousItem.Renderer.material = _previousItem.PreviousMaterial;
                    if (_previousItem.OutlineObject != null) Destroy(_previousItem.OutlineObject);
                }

                renderer = item.transform.GetComponent<Renderer>();
                _itemHighlight.transform.parent = item.transform;
                _itemHighlight.transform.localScale = Vector3.one;
                _itemHighlight.transform.localPosition = Vector3.zero;
                _itemHighlight.transform.localRotation = Quaternion.Euler(0, 0, 0);
                _itemHFilter.mesh = item.GetComponent<MeshFilter>().mesh;
                _itemHighlight.SetActive(true);
                _previousItem = new PreviousEntry() { Renderer = renderer, PreviousMaterial = renderer.material };
            }
            if (interactable != null) {
                _nearestInteractable = interactable;
                renderer = intObj.GetComponent<Renderer>();
                _nearestInteractableTransform = intObj;

                if (_previousInteractable.Renderer != null) {
                    _previousInteractable.Renderer.material = _previousInteractable.PreviousMaterial;
                }

                _interactableHighlight.transform.parent = intObj.transform;
                _interactableHighlight.transform.localPosition = Vector3.zero;
                _interactableHighlight.transform.localScale = Vector3.one;
                _interactableHighlight.transform.localRotation = Quaternion.Euler(0, 0, 0);
                _interactableHFilter.mesh = intObj.GetComponent<MeshFilter>().mesh;
                _interactableHighlight.SetActive(true);
                _previousInteractable = new PreviousEntry() { Renderer = renderer, PreviousMaterial = renderer.material };
                //renderer.material = _highlightMaterial;
            }
        }

        private void HighlightTarget() {
            if (_heldTorch == null && _heldItem == null) return;
            if (_heldTorch == null && !_heldItem.Throwable) return;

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
                _targetableHighlight.transform.parent = target.transform;
                _targetableHighlight.transform.localPosition = Vector3.zero;
                _targetableHighlight.transform.localScale = Vector3.one;
                _targetableHighlight.transform.localRotation = Quaternion.Euler(0, 0, 0);
                _targetableHFilter.mesh = target.GetComponent<MeshFilter>().mesh;
                _targetableHighlight.SetActive(true);
                //renderer.material = _highlightMaterial;
            }
        }

        public void PickupItem(Pickupable_Item_Base item) {
            if (_heldItem != null) return;
            State = InventoryState.HasItem;
            _heldItem = item;
            _player.MovementSpeed = _player.MovementSpeed * item.SpeedMultiplier;
            item.PickUp(this);
            item.transform.position = _heldTorchPosition.position;
        }

        public Pickupable_Item_Base GetNearestItem() => _nearestItem;
        public Transform GetNearestInteractable() => _nearestInteractableTransform;
        public Transform GetNearestTarget() => _nearestTarget;

        public void PickedUpTorch(Lit_Flammable_Object torch) {
            if (_heldTorch != null) return;
            _heldTorch = torch;
            torch.transform.SetParent(transform);
            torch.transform.localPosition = _heldTorchPosition.localPosition;
        }

        //Find target within radius
        //Check if player is facing the target
        //Calculate path from player to target for the item to follow
        //Fire a Throw() method on the item, for items that have unique logic when thrown
        private void ThrowItem() {
            if (_nearestTarget == null) return;
            //if (_heldItem == null || !HeldItem.Throwable) return;
            if (_heldItem == null && _heldTorch == null) return;
            Throw_Path path;
            _itemHighlight.transform.parent = null;
            if (_heldItem != null && _heldItem.Throwable) {
                path = new Throw_Path() { Point0 = _heldItem.transform.position, Point1 = _heldItem.transform.position + (Vector3.up * 5f), Point2 = _nearestTarget.position + (Vector3.up * 1.5f), Point3 = _nearestTarget.position };
                StartCoroutine(DoThrow(path, false, _nearestTarget));
                _heldItem.LockedInPlace = true;
                _heldItem.Throw(path, _nearestTarget);
                DropItem();
            }else if (_heldTorch != null) {
                path = new Throw_Path() { Point0 = _heldTorch.transform.position, Point1 = _heldTorch.transform.position + (Vector3.up * 5f), Point2 = _nearestTarget.position + (Vector3.up * 1.5f), Point3 = _nearestTarget.position };
                StartCoroutine(DoThrow(path, true, _nearestTarget));
                _heldTorch.GetComponent<Pickupable_Item_Base>().Throw(path, _nearestTarget);
                _heldTorch.transform.SetParent(null);
                _heldTorch = null;
            }
        }

        public void UseItem() {
            if (_heldItem == null) return;
            _heldItem.Use(this);
        }
        public void DropItem(bool ignoreWallCheck = false) {
            if (HeldItem == null) return;
            if (Physics.Raycast(transform.position, transform.forward, 0.5f) && !ignoreWallCheck) return;
            State = InventoryState.EmptyHanded;
            _heldItem.transform.parent = _heldItem.OriginalParent;
            _heldItem.transform.position = _player.transform.position + (_player.transform.forward * 0.5f);
            _player.MovementSpeed = _player.BaseSpeed;
            _heldItem.Drop(this);
            _heldItem = null;
            _heldTorch = null;
        }

        private IEnumerator DoThrow(Throw_Path path, bool useTorch = false, Transform target = null) {
            Transform item = useTorch ? _heldTorch.transform : _heldItem.transform;
            Pickupable_Item_Base itemBase = _heldItem;
            float currentTime = 0;
            while (currentTime < 1f && item != null) {
                currentTime += Time.deltaTime;
                item.position = target == null ? Maths_Helpers.GetPointOnBezier(path.Point0, path.Point1, path.Point2, path.Point3, currentTime) : Maths_Helpers.GetPointOnBezier(path.Point0, path.Point1, target.position + Vector3.up * 1.5f, target.position, currentTime);
                yield return new WaitForEndOfFrame();
            }
            if(!useTorch) itemBase.LockedInPlace = false;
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