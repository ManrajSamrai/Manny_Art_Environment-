// -----------------------------------------------------------------------------
// File: [Character_Outliner]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: (23/06/2025]
// Description: [Simple camera obstruction checker that enables the character's outline if the camera is blocked.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Player {
    public class Character_Outliner : MonoBehaviour {
        [SerializeField] private Transform _player;
        [SerializeField] private GameObject _playerOutline;
        private bool _outlineEnabled { get => _playerOutline.activeSelf; set {
                _playerOutline.SetActive(value);
            } }

        private void LateUpdate() {
            bool isObstruct = Physics.Raycast(transform.position, (_player.position - transform.position), out RaycastHit hit, Vector3.Distance(transform.position, _player.position));
            if (isObstruct && hit.collider.isTrigger) isObstruct = false;
            _outlineEnabled = isObstruct && hit.transform != _player && !hit.transform.IsChildOf(_player);
        }
    }
}