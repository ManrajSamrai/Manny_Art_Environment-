// -----------------------------------------------------------------------------
// File: [Cold_Counter]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Component controlling the temperature/cold mechanic for the ice biome.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace LostRealms.Level.Hazards {
    public class Cold_Counter : MonoBehaviour {
        [SerializeField] private GameObject _coldMeter;
        [SerializeField] private UnityEngine.UI.Image _coldImage;
        [SerializeField, Min(0)] private float _buildUpInterval = 0.5f;
        [Header("[== Player related stuff ==]")]
        [SerializeField] private Player_Movement _player;
        [SerializeField, Range(0f, 1f), Tooltip("The multiplier to apply to the player's speed. Lower value = slower speed.")] private float _movementMultiplier = 0.2f;
        private uint _increaseAmount = 1;
        [SerializeField, HideInInspector] private uint _currentCold = 0;
        private float _originalPlayerSpeed = 0;
        private bool _enableBuildUp = false;

        private void Awake() {
            _originalPlayerSpeed = _player._movementSpeed;
        }

        public void BeginCold(uint increaseAmount = 1, float interval = 0.5f) {
            _enableBuildUp = true;
            _buildUpInterval = interval;
            _increaseAmount = increaseAmount;
            StartCoroutine(HandleColdBuildup());
        }

        public void EndCold() {
            _enableBuildUp = false;
        }

        public void BeginHeat(uint decreaseAmount = 1, float interval = 0.5f) {
            _increaseAmount = decreaseAmount;
            _buildUpInterval = interval;
            _enableBuildUp = true;
            StartCoroutine(HandleHeatTimer());
        }

        public void EndHeat() {
            _enableBuildUp = false;
        }

        private IEnumerator HandleHeatTimer() {
            while (_enableBuildUp && _currentCold > 0) {
                yield return new WaitForSeconds(_buildUpInterval);
                _currentCold -= _increaseAmount;
                _coldImage.fillAmount = (float)_currentCold / 100;
            }
            if(_currentCold <= 50) {
                _player._movementSpeed = _originalPlayerSpeed;
            }
        }

        private IEnumerator HandleColdBuildup() {
            while (_enableBuildUp && _currentCold < 100) {
                yield return new WaitForSeconds(_buildUpInterval);
                _currentCold += _increaseAmount;
                _currentCold = (uint)Mathf.RoundToInt(Mathf.Clamp(_currentCold, 0, 100));
                _coldImage.fillAmount = (float)_currentCold / 100;
            }
            if (_currentCold >= 100) {
                _player._movementSpeed *= _movementMultiplier;
            } else {
                _player._movementSpeed = _originalPlayerSpeed;
            }
        }
    }
}