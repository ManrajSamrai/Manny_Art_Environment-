// -----------------------------------------------------------------------------
// File: [Moving_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [30/05/2025]
// Description: [Basic moving platform that moves between the provided points.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [30/05/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using UnityEngine;

namespace LostRealms.Level {
    public class Moving_Platform : MonoBehaviour {
        [SerializeField, Tooltip("The points in the level that the platform will move between.")] private Transform[] _moveTargets;
        [SerializeField] private float _platformSpeed = 5f;
        [SerializeField, Tooltip("How many seconds the platform will stay stationary for when reaching their destination.")] private float _stationaryTime = 1f;
        private int _currentPointIndex = 0;
        private float _currentIdleTime = 0;
        private bool _reverseDirection = false;

        private void FixedUpdate() { // Using FixedUpdate so that it moves the platform in time with the physics engine to prevent awkward jitter for the player.
            if(Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position) <= 0f && _currentIdleTime <= 0) {
                _currentIdleTime = _stationaryTime;
                if (_reverseDirection) {
                    if(_currentPointIndex - 1 < 0) {
                        _reverseDirection = false;
                        _currentPointIndex++;
                    } else {
                        _currentPointIndex--;
                    }
                } else {
                    if (_currentPointIndex + 1 >= _moveTargets.Length) {
                        _currentPointIndex--;
                        _reverseDirection = true;
                    } else {
                        _currentPointIndex++;
                    }
                }
            }
            if(_currentIdleTime > 0) {
                _currentIdleTime -= Time.fixedDeltaTime;
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, _moveTargets[_currentPointIndex].position, _platformSpeed * Time.fixedDeltaTime);
        }

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if(other.transform.parent == transform) return;
            other.transform.SetParent(transform);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if (other.transform.parent != transform) return;
            other.transform.SetParent(null);
        }
    }
}