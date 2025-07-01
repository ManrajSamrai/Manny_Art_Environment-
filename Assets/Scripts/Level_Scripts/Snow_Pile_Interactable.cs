// -----------------------------------------------------------------------------
// File: [Snow_Pile_Interactable]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [16/06/2025]
// Description: [Class that handles the player interacting with snow piles to collect snowball to throw at targets.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level {
    public class Snow_Pile_Interactable : MonoBehaviour, IInteractable {
        [SerializeField] private GameObject _snowballPrefab;
        [SerializeField, Range(0, 10)] private int _maxSnowballAmount = 5;
        private Player_item_Handler _itemHandler;
        private int _currentCount = 0;
        private Vector3 _originalScale;
        private Vector3 _originalPosition;

        private void Start() {
            _currentCount = _maxSnowballAmount;
            _originalScale = transform.localScale;
            _originalPosition = transform.position;
        }

        public void Interact(Player_item_Handler player) {
            if (_currentCount <= 0) return;
            _itemHandler = player;
            OnSnowInteract();
        }

        private void OnSnowInteract() {
            GameObject snowball = Instantiate(_snowballPrefab, null);
            Pickupable_Item_Base item = snowball.GetComponent<Pickupable_Item_Base>();
            if(_itemHandler.HeldItem != null) {
                _itemHandler.DropItem();
            }
            _itemHandler.PickupItem(item);
            _currentCount--;
            float perc = (float)_currentCount / (float)_maxSnowballAmount;
            transform.localScale = _originalScale -  (_originalScale * (1 - perc));
            if (_currentCount <= 0) gameObject.SetActive(false);//Destroy(gameObject);
        }
    }
}